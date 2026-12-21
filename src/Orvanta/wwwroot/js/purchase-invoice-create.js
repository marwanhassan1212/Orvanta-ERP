
"use strict";

function initializePurchaseInvoiceCreate() {

    // =========================================
    // ELEMENTS
    // =========================================

    const form = document.getElementById("purchaseInvoiceForm");
    const receiptSelect = document.getElementById("goodsReceiptSelect");

    const itemsBody = document.getElementById("invoiceItemsBody");
    const itemsTableContainer = document.getElementById("itemsTableContainer");
    const emptyState = document.getElementById("itemsEmptyState");
    const loadingState = document.getElementById("itemsLoading");
    const errorState = document.getElementById("itemsError");

    const invoiceDiscountInput = document.getElementById("invoiceDiscount");

    const supplierNameInput = document.getElementById("supplierName");
    const receiptNumberInput = document.getElementById("receiptNumber");

    const selectedItemsCount = document.getElementById("selectedItemsCount");

    const summarySubTotal = document.getElementById("summarySubTotal");
    const summaryItemsDiscount = document.getElementById("summaryItemsDiscount");
    const summaryInvoiceDiscount = document.getElementById("summaryInvoiceDiscount");
    const summaryTax = document.getElementById("summaryTax");
    const summaryTotal = document.getElementById("summaryTotal");

    if (
        !form ||
        !receiptSelect ||
        !itemsBody ||
        !supplierNameInput ||
        !receiptNumberInput ||
        !invoiceDiscountInput ||
        !summarySubTotal ||
        !summaryItemsDiscount ||
        !summaryInvoiceDiscount ||
        !summaryTax ||
        !summaryTotal ||
        !selectedItemsCount ||
        !itemsTableContainer ||
        !emptyState ||
        !loadingState ||
        !errorState
    ) {
        console.error("Purchase Invoice Create: Required elements are missing.");
        return;
    }

    const itemsUrl = receiptSelect.dataset.itemsUrl;

    let currentRequest = null;
    let isReceiptLoaded = false;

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
        return `${toNumber(value).toLocaleString("en-EG", {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        })} EGP`;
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

    function resetReceiptInformation() {
        supplierNameInput.value = "";
        receiptNumberInput.value = "";
        isReceiptLoaded = false;
    }

    function showReceiptInformationLoading() {
        supplierNameInput.value = "Loading supplier...";
        receiptNumberInput.value = "Loading receipt...";
    }

    function resetSummary() {
        summarySubTotal.textContent = formatMoney(0);
        summaryItemsDiscount.textContent = formatMoney(0);
        summaryInvoiceDiscount.textContent = formatMoney(0);
        summaryTax.textContent = formatMoney(0);
        summaryTotal.textContent = formatMoney(0);

        selectedItemsCount.textContent = "0 Selected";
    }

    // =========================================
    // INPUT CREATION
    // =========================================

    function createInput({
        name,
        value,
        min,
        max,
        step,
        className = "pi-item-input",
        disabled = false
    }) {

        const input = document.createElement("input");

        input.type = "number";
        input.name = name;
        input.value = value;

        if (min !== undefined) input.min = min;
        if (max !== undefined) input.max = max;
        if (step !== undefined) input.step = step;

        input.className = className;
        input.disabled = disabled;

        return input;
    }

    function createHiddenInput(name, value) {

        const input = document.createElement("input");

        input.type = "hidden";
        input.name = name;
        input.value = value ?? "";

        return input;
    }

    function createCell(content, className = "") {

        const cell = document.createElement("td");

        if (content instanceof Node) {
            cell.appendChild(content);
        } else {
            cell.textContent = content ?? "";
        }

        if (className) {
            cell.className = className;
        }

        return cell;
    }

    // =========================================
    // RENDER ITEMS
    // =========================================

    function renderItems(items) {

        itemsBody.replaceChildren();

        if (!Array.isArray(items) || items.length === 0) {

            showError(
                "No available uninvoiced items were found in this goods receipt."
            );

            resetSummary();
            return;
        }

        items.forEach(function (item, index) {

            const goodsReceiptItemId =
                getValue(item, "goodsReceiptItemId", "GoodsReceiptItemId");

            const productId =
                getValue(item, "productId", "ProductId");

            const productName =
                getValue(item, "productName", "ProductName");

            const sku =
                getValue(item, "sku", "SKU");

            const receivedQuantity =
                toNumber(getValue(item, "receivedQuantity", "ReceivedQuantity"));

            const previouslyInvoicedQuantity =
                toNumber(getValue(
                    item,
                    "previouslyInvoicedQuantity",
                    "PreviouslyInvoicedQuantity"
                ));

            const availableQuantity =
                toNumber(getValue(item, "availableQuantity", "AvailableQuantity"));

            const unitPrice =
                toNumber(getValue(item, "unitPrice", "UnitPrice"));

            const row = document.createElement("tr");

            row.dataset.available = availableQuantity;

            // Hidden properties

            row.appendChild(createHiddenInput(
                `Items[${index}].GoodsReceiptItemId`,
                goodsReceiptItemId
            ));

            row.appendChild(createHiddenInput(
                `Items[${index}].ProductId`,
                productId
            ));

            row.appendChild(createHiddenInput(
                `Items[${index}].ProductName`,
                productName
            ));

            row.appendChild(createHiddenInput(
                `Items[${index}].SKU`,
                sku
            ));

            row.appendChild(createHiddenInput(
                `Items[${index}].ReceivedQuantity`,
                receivedQuantity
            ));

            row.appendChild(createHiddenInput(
                `Items[${index}].PreviouslyInvoicedQuantity`,
                previouslyInvoicedQuantity
            ));

            row.appendChild(createHiddenInput(
                `Items[${index}].AvailableQuantity`,
                availableQuantity
            ));

            // Selection

            const checkbox = document.createElement("input");

            checkbox.type = "checkbox";
            checkbox.name = `Items[${index}].IsSelected`;
            checkbox.value = "true";
            checkbox.className = "pi-item-checkbox";

            const checkboxCell = document.createElement("td");

            checkboxCell.appendChild(checkbox);

            checkboxCell.appendChild(createHiddenInput(
                `Items[${index}].IsSelected`,
                "false"
            ));

            row.appendChild(checkboxCell);

            row.appendChild(createCell(productName, "pi-item-product"));
            row.appendChild(createCell(sku || "—"));
            row.appendChild(createCell(receivedQuantity));
            row.appendChild(createCell(previouslyInvoicedQuantity));
            row.appendChild(createCell(availableQuantity));

            // Quantity

            const quantityInput = createInput({
                name: `Items[${index}].Quantity`,
                value: "0.001",
                min: "0.001",
                max: availableQuantity,
                step: "0.001"
            });

            row.appendChild(createCell(quantityInput));

            // Unit Price

            const unitPriceInput = createInput({
                name: `Items[${index}].UnitPrice`,
                value: unitPrice.toFixed(2),
                min: "0",
                step: "0.01",
                disabled: true
            });

            row.appendChild(createCell(unitPriceInput));

            // Item Discount

            const discountInput = createInput({
                name: `Items[${index}].Discount`,
                value: "0",
                min: "0",
                step: "0.01",
                disabled: true
            });

            row.appendChild(createCell(discountInput));

            // Item Tax

            const taxInput = createInput({
                name: `Items[${index}].TaxAmount`,
                value: "0",
                min: "0",
                step: "0.01",
                disabled: true
            });

            row.appendChild(createCell(taxInput));

            // Line Total

            const lineTotalCell = createCell(
                formatMoney(0),
                "pi-item-total"
            );

            lineTotalCell.classList.add("line-total");

            row.appendChild(lineTotalCell);

            itemsBody.appendChild(row);

            // Enable / Disable inputs

            checkbox.addEventListener("change", function () {

                const enabled = checkbox.checked;

                unitPriceInput.disabled = !enabled;
                discountInput.disabled = !enabled;
                taxInput.disabled = !enabled;

                if (enabled) {

                    quantityInput.value = availableQuantity;

                } else {

                    quantityInput.value = "0.001";
                    discountInput.value = "0";
                    taxInput.value = "0";

                }

                calculateInvoice();
            });

            [
                quantityInput,
                unitPriceInput,
                discountInput,
                taxInput
            ].forEach(function (input) {

                input.addEventListener("input", calculateInvoice);

            });

        });

        showItemsTable();
        calculateInvoice();
    }

    // =========================================
    // LOAD GOODS RECEIPT
    // =========================================

    async function loadReceiptItems(goodsReceiptId) {

        if (currentRequest) {
            currentRequest.abort();
            currentRequest = null;
        }

        itemsBody.replaceChildren();

        resetReceiptInformation();
        resetSummary();

        if (!goodsReceiptId) {
            showEmptyState();
            return;
        }

        if (!itemsUrl) {
            showError("Goods Receipt URL is missing.");
            console.error("Missing data-items-url attribute.");
            return;
        }

        const requestController = new AbortController();

        currentRequest = requestController;

        showLoadingState();
        showReceiptInformationLoading();

        try {

            const url =
                `${itemsUrl}?goodsReceiptId=${encodeURIComponent(goodsReceiptId)}`;

            const response = await fetch(url, {
                method: "GET",
                headers: {
                    "Accept": "application/json"
                },
                signal: requestController.signal
            });

            if (!response.ok) {

                const errorText = await response.text();

                console.error(
                    "Server response:",
                    response.status,
                    errorText
                );

                throw new Error(
                    `Failed to load Goods Receipt. Status: ${response.status}`
                );
            }

            const result = await response.json();

            if (currentRequest !== requestController) {
                return;
            }

            console.log("Goods Receipt Response:", result);

            const supplierName =
                getValue(result, "supplierName", "SupplierName");

            const receiptNumber =
                getValue(result, "receiptNumber", "ReceiptNumber");

            const items =
                getValue(result, "items", "Items");

            if (!supplierName) {
                throw new Error("Supplier information was not returned.");
            }

            if (!receiptNumber) {
                throw new Error("Goods Receipt Number was not returned.");
            }

            if (!Array.isArray(items)) {
                throw new Error("Goods Receipt items were not returned correctly.");
            }

            supplierNameInput.value = supplierName;
            receiptNumberInput.value = receiptNumber;

            isReceiptLoaded = true;

            renderItems(items);

        }
        catch (error) {

            if (error.name === "AbortError") {
                return;
            }

            console.error("Purchase Invoice Error:", error);

            resetReceiptInformation();

            showError(
                error.message || "Failed to load Goods Receipt."
            );

        }
        finally {

            if (currentRequest === requestController) {
                currentRequest = null;
            }

        }
    }

    // =========================================
    // CALCULATE INVOICE
    // =========================================

    function calculateInvoice() {

        let subTotal = 0;
        let itemsDiscount = 0;
        let taxAmount = 0;
        let selectedCount = 0;

        const rows = itemsBody.querySelectorAll("tr");

        rows.forEach(function (row) {

            const checkbox = row.querySelector(
                'input[type="checkbox"]'
            );

            const inputs = row.querySelectorAll(
                'input[type="number"]'
            );

            const quantityInput = inputs[0];
            const unitPriceInput = inputs[1];
            const discountInput = inputs[2];
            const taxInput = inputs[3];

            const lineTotalCell = row.querySelector(".line-total");

            if (!checkbox.checked) {

                lineTotalCell.textContent = formatMoney(0);

                quantityInput.setCustomValidity("");
                unitPriceInput.setCustomValidity("");
                discountInput.setCustomValidity("");
                taxInput.setCustomValidity("");

                return;
            }

            selectedCount++;

            const availableQuantity = toNumber(row.dataset.available);

            const quantity = toNumber(quantityInput.value);
            const unitPrice = toNumber(unitPriceInput.value);
            const discount = toNumber(discountInput.value);
            const tax = toNumber(taxInput.value);

            const grossAmount = quantity * unitPrice;

            const lineDiscount = Math.max(0, discount);
            const lineTax = Math.max(0, tax);

            const lineTotal = grossAmount - lineDiscount + lineTax;

            subTotal += grossAmount;
            itemsDiscount += lineDiscount;
            taxAmount += lineTax;

            lineTotalCell.textContent = formatMoney(lineTotal);

            quantityInput.setCustomValidity(
                quantity > availableQuantity
                    ? "Quantity cannot exceed the available quantity."
                    : quantity < 0.001
                        ? "Quantity must be greater than zero."
                        : ""
            );

            unitPriceInput.setCustomValidity(
                unitPrice < 0
                    ? "Unit price cannot be negative."
                    : ""
            );

            discountInput.setCustomValidity(
                discount < 0
                    ? "Discount cannot be negative."
                    : discount > grossAmount
                        ? "Discount cannot exceed the item gross amount."
                        : ""
            );

            taxInput.setCustomValidity(
                tax < 0
                    ? "Tax cannot be negative."
                    : ""
            );

        });

        const invoiceDiscount = Math.max(
            0,
            toNumber(invoiceDiscountInput.value)
        );

        const amountBeforeInvoiceDiscount =
            subTotal - itemsDiscount;

        const total =
            amountBeforeInvoiceDiscount -
            invoiceDiscount +
            taxAmount;

        summarySubTotal.textContent = formatMoney(subTotal);
        summaryItemsDiscount.textContent = formatMoney(itemsDiscount);
        summaryInvoiceDiscount.textContent = formatMoney(invoiceDiscount);
        summaryTax.textContent = formatMoney(taxAmount);
        summaryTotal.textContent = formatMoney(total);

        selectedItemsCount.textContent =
            `${selectedCount} Selected`;

        invoiceDiscountInput.setCustomValidity(
            invoiceDiscount > amountBeforeInvoiceDiscount
                ? "Invoice discount cannot exceed the amount after item discounts."
                : invoiceDiscount < 0
                    ? "Invoice discount cannot be negative."
                    : ""
        );
    }

    // =========================================
    // EVENTS
    // =========================================

    receiptSelect.addEventListener("change", function () {

        loadReceiptItems(this.value);

    });

    invoiceDiscountInput.addEventListener("input", calculateInvoice);

    // =========================================
    // FORM SUBMIT
    // =========================================

    form.addEventListener("submit", function (event) {

        calculateInvoice();

        if (currentRequest || !isReceiptLoaded) {

            event.preventDefault();

            showError(
                "Please wait until Goods Receipt data finishes loading."
            );

            return;
        }

        const selectedRows = itemsBody.querySelectorAll(
            'input[type="checkbox"]:checked'
        );

        if (selectedRows.length === 0) {

            event.preventDefault();

            showError(
                "Please select at least one product for the invoice."
            );

            return;
        }

        const invalidInput = form.querySelector(":invalid");

        if (invalidInput) {

            event.preventDefault();

            invalidInput.reportValidity();

        }

    });

    // =========================================
    // INITIAL STATE
    // =========================================

    const availableReceiptOptions = Array.from(receiptSelect.options)
        .filter(option => option.value && option.value.trim() !== "");

    if (receiptSelect.value) {

        loadReceiptItems(receiptSelect.value);

    }
    else if (availableReceiptOptions.length === 1) {

        receiptSelect.value = availableReceiptOptions[0].value;

        loadReceiptItems(receiptSelect.value);

    }
    else {

        resetReceiptInformation();
        showEmptyState();
        resetSummary();

    }

}

// =========================================
// INITIALIZE
// =========================================

if (document.readyState === "loading") {

    document.addEventListener(
        "DOMContentLoaded",
        initializePurchaseInvoiceCreate
    );

} else {

    initializePurchaseInvoiceCreate();

}
