"use strict";

function initializeSalesInvoiceCreate() {

    // =========================================
    // ELEMENTS
    // =========================================

    const form = document.getElementById("salesInvoiceForm");
    const orderSelect = document.getElementById("salesOrderSelect");

    const itemsBody = document.getElementById("invoiceItemsBody");
    const itemsTableContainer = document.getElementById("itemsTableContainer");
    const emptyState = document.getElementById("itemsEmptyState");
    const loadingState = document.getElementById("itemsLoading");
    const errorState = document.getElementById("itemsError");

    const customerNameInput = document.getElementById("customerName");
    const orderNumberInput = document.getElementById("orderNumber");

    const selectedItemsCount = document.getElementById("selectedItemsCount");

    const summarySubTotal = document.getElementById("summarySubTotal");
    const summaryDiscount = document.getElementById("summaryDiscount");
    const summaryTax = document.getElementById("summaryTax");
    const summaryTotal = document.getElementById("summaryTotal");

    const createButton = document.getElementById("createInvoiceButton");

    if (
        !form ||
        !orderSelect ||
        !itemsBody ||
        !itemsTableContainer ||
        !emptyState ||
        !loadingState ||
        !errorState ||
        !customerNameInput ||
        !orderNumberInput ||
        !selectedItemsCount ||
        !summarySubTotal ||
        !summaryDiscount ||
        !summaryTax ||
        !summaryTotal ||
        !createButton
    ) {
        console.error("Sales Invoice Create: Required elements are missing.");
        return;
    }

    const detailsUrl = orderSelect.dataset.detailsUrl;

    let currentRequest = null;
    let isOrderLoaded = false;

    // =========================================
    // HELPERS
    // =========================================

    function getValue(item, camelName, pascalName) {
        return item?.[camelName] ?? item?.[pascalName];
    }

    function toNumber(value) {
        const number = Number(value);
        return Number.isFinite(number) ? number : 0;
    }

    function formatMoney(value) {
        return `${
    toNumber(value).toLocaleString("en-EG", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    })
} EGP`;
    }

    function formatQuantity(value) {
        return toNumber(value).toLocaleString("en-EG", {
            minimumFractionDigits: 0,
            maximumFractionDigits: 3
        });
    }

    // =========================================
    // STATES
    // =========================================

    function showEmptyState() {
        emptyState.hidden = false;
        itemsTableContainer.hidden = true;
        loadingState.hidden = true;
        errorState.hidden = true;
    }

    function showLoadingState() {
        emptyState.hidden = true;
        itemsTableContainer.hidden = true;
        loadingState.hidden = false;
        errorState.hidden = true;
    }

    function showError(message) {
        emptyState.hidden = true;
        itemsTableContainer.hidden = true;
        loadingState.hidden = true;
        errorState.hidden = false;
        errorState.textContent = message;
    }

    function showItemsTable() {
        emptyState.hidden = true;
        itemsTableContainer.hidden = false;
        loadingState.hidden = true;
        errorState.hidden = true;
    }

    // =========================================
    // RESET
    // =========================================

    function resetOrderInformation() {
        customerNameInput.value = "";
        orderNumberInput.value = "";
        isOrderLoaded = false;
        createButton.disabled = true;
    }

    function resetSummary() {
        summarySubTotal.textContent = formatMoney(0);
        summaryDiscount.textContent = formatMoney(0);
        summaryTax.textContent = formatMoney(0);
        summaryTotal.textContent = formatMoney(0);
        selectedItemsCount.textContent = "0 Items";
    }

    function resetItems() {
        itemsBody.replaceChildren();
        resetSummary();
    }

    // =========================================
    // TABLE CELLS
    // =========================================

    function createCell(content, className = "") {
        const cell = document.createElement("td");
        cell.textContent = content ?? "";

        if (className) {
            cell.className = className;
        }

        return cell;
    }

    // =========================================
    // RENDER SALES ORDER ITEMS
    // =========================================

    function renderItems(items) {

        itemsBody.replaceChildren();

        if (!Array.isArray(items) || items.length === 0) {
            resetSummary();
            showError("No products were found in this sales order.");
            return false;
        }

        items.forEach(function (item) {

            const productName =
                getValue(item, "productName", "ProductName");

            const sku =
                getValue(item, "sku", "SKU");

            const quantity =
                toNumber(getValue(item, "quantity", "Quantity"));

            const unitPrice =
                toNumber(getValue(item, "unitPrice", "UnitPrice"));

            const discount =
                toNumber(getValue(item, "discount", "Discount"));

            const lineTotal =
                toNumber(getValue(item, "lineTotal", "LineTotal"));

            const row = document.createElement("tr");

            row.appendChild(createCell(productName, "si-item-product"));
            row.appendChild(createCell(sku || "—"));
            row.appendChild(createCell(formatQuantity(quantity)));
            row.appendChild(createCell(formatMoney(unitPrice)));
            row.appendChild(createCell(formatMoney(discount)));
            row.appendChild(createCell(formatMoney(lineTotal), "si-item-total"));

            itemsBody.appendChild(row);
        });

        selectedItemsCount.textContent = `${ items.length } Items`;

        showItemsTable();

        return true;
    }

    // =========================================
    // LOAD SALES ORDER DETAILS
    // =========================================

    async function loadSalesOrderDetails(salesOrderId) {

        if (currentRequest) {
            currentRequest.abort();
            currentRequest = null;
        }

        resetItems();
        resetOrderInformation();

        if (!salesOrderId) {
            showEmptyState();
            return;
        }

        if (!detailsUrl) {
            showError("Sales Order details URL is missing.");
            console.error("Missing data-details-url attribute.");
            return;
        }

        const requestController = new AbortController();
        currentRequest = requestController;

        showLoadingState();

        customerNameInput.value = "Loading customer...";
        orderNumberInput.value = "Loading sales order...";

        try {

            const url = `${detailsUrl}?salesOrderId=${encodeURIComponent(salesOrderId)}`;

            const response = await fetch(url, {
                method: "GET",
                headers: {
                    "Accept": "application/json"
                },
                signal: requestController.signal
            });

            if (!response.ok) {

                let errorMessage =
                    `Failed to load Sales Order.Status: ${ response.status }`;

                try {
                    const errorResult = await response.json();

                    errorMessage =
                        getValue(errorResult, "message", "Message") ||
                        errorMessage;
                }
                catch {
                    // Keep default error message.
                }

                throw new Error(errorMessage);
            }

            const result = await response.json();

            if (currentRequest !== requestController) {
                return;
            }

            const customerName =
                getValue(result, "customerName", "CustomerName");

            const orderNumber =
                getValue(result, "orderNumber", "OrderNumber");

            const subTotal =
                toNumber(getValue(result, "subTotal", "SubTotal"));

            const discount =
                toNumber(getValue(result, "discount", "Discount"));

            const taxAmount =
                toNumber(getValue(result, "taxAmount", "TaxAmount"));

            const totalAmount =
                toNumber(getValue(result, "totalAmount", "TotalAmount"));

            const items =
                getValue(result, "items", "Items");

            if (!customerName || !orderNumber) {
                throw new Error("Sales Order information is incomplete.");
            }

            if (!Array.isArray(items)) {
                throw new Error("Sales Order items were not returned correctly.");
            }

            if (items.length === 0) {
                throw new Error("This Sales Order has no items.");
            }

            customerNameInput.value = customerName;
            orderNumberInput.value = orderNumber;

            summarySubTotal.textContent = formatMoney(subTotal);
            summaryDiscount.textContent = formatMoney(discount);
            summaryTax.textContent = formatMoney(taxAmount);
            summaryTotal.textContent = formatMoney(totalAmount);

            const renderedSuccessfully = renderItems(items);

            if (!renderedSuccessfully) {
                resetOrderInformation();
                return;
            }

            isOrderLoaded = true;
            createButton.disabled = false;

        }
        catch (error) {

            if (error.name === "AbortError") {
                return;
            }

            if (currentRequest !== requestController) {
                return;
            }

            console.error("Sales Invoice Error:", error);

            resetOrderInformation();

            showError(
                error.message || "Failed to load Sales Order."
            );

        }
        finally {

            if (currentRequest === requestController) {
                currentRequest = null;

                if (!isOrderLoaded) {
                    createButton.disabled = true;
                }
            }
        }
    }

    // =========================================
    // EVENTS
    // =========================================

    orderSelect.addEventListener("change", function () {
        loadSalesOrderDetails(this.value);
    });

    // =========================================
    // FORM SUBMIT
    // =========================================

    form.addEventListener("submit", function (event) {

        if (currentRequest || !isOrderLoaded) {

            event.preventDefault();

            showError(
                "Please select a valid Sales Order with an eligible delivery first."
            );

            return;
        }

        if (!orderSelect.value) {

            event.preventDefault();

            showError("Please select a Sales Order.");

            orderSelect.focus();

            return;
        }

        const invoiceDateInput =
            form.querySelector('[name="InvoiceDate"]');

        const dueDateInput =
            form.querySelector('[name="DueDate"]');

        if (
            invoiceDateInput &&
            dueDateInput &&
            invoiceDateInput.value &&
            dueDateInput.value &&
            dueDateInput.value < invoiceDateInput.value
        ) {

            event.preventDefault();

            dueDateInput.setCustomValidity(
                "Due Date cannot be earlier than Invoice Date."
            );

            dueDateInput.reportValidity();

            return;
        }

        if (dueDateInput) {
            dueDateInput.setCustomValidity("");
        }

        createButton.disabled = true;
    });

    // =========================================
    // DATE VALIDATION
    // =========================================

    const invoiceDateInput =
        form.querySelector('[name="InvoiceDate"]');

    const dueDateInput =
        form.querySelector('[name="DueDate"]');

    if (dueDateInput) {

        dueDateInput.addEventListener("input", function () {

            if (
                invoiceDateInput &&
                invoiceDateInput.value &&
                dueDateInput.value &&
                dueDateInput.value < invoiceDateInput.value
            ) {

                dueDateInput.setCustomValidity(
                    "Due Date cannot be earlier than Invoice Date."
                );

            } else {

                dueDateInput.setCustomValidity("");
            }
        });
    }

    // =========================================
    // INITIAL STATE
    // =========================================

    resetOrderInformation();
    resetItems();
    showEmptyState();

    if (orderSelect.value) {
        loadSalesOrderDetails(orderSelect.value);
    }
}

// =========================================
// INITIALIZE
// =========================================

if (document.readyState === "loading") {

    document.addEventListener(
        "DOMContentLoaded",
        initializeSalesInvoiceCreate
    );

} else {

    initializeSalesInvoiceCreate();
}
