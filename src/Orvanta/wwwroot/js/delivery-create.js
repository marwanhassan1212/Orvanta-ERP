
document.addEventListener("DOMContentLoaded", function () {

    // =====================================
    // DOM Elements
    // =====================================

    const form = document.getElementById("deliveryForm");

    const salesOrderSelect = document.getElementById("salesOrderSelect");
    const warehouseSelect = document.getElementById("warehouseSelect");

    const itemsBody = document.getElementById("deliveryItemsBody");
    const placeholder = document.getElementById("itemsPlaceholder");
    const tableContainer = document.getElementById("itemsTableContainer");
    const itemsFooter = document.getElementById("itemsFooter");

    const orderNumber = document.getElementById("orderNumber");
    const customerName = document.getElementById("customerName");

    const selectedItemsCount = document.getElementById("selectedItemsCount");
    const footerSelectedItemsCount = document.getElementById("footerSelectedItemsCount");
    const totalQuantity = document.getElementById("totalQuantity");

    const summaryOrderNumber = document.getElementById("summaryOrderNumber");
    const summaryItemCount = document.getElementById("summaryItemCount");
    const summaryQuantity = document.getElementById("summaryQuantity");

    const saveButton = document.getElementById("saveDeliveryBtn");

    const requiredElements = [
        form,
        salesOrderSelect,
        warehouseSelect,
        itemsBody,
        placeholder,
        tableContainer,
        itemsFooter,
        orderNumber,
        customerName,
        selectedItemsCount,
        footerSelectedItemsCount,
        totalQuantity,
        summaryOrderNumber,
        summaryItemCount,
        summaryQuantity
    ];

    if (requiredElements.some(element => !element)) {
        console.error(
            "Delivery Create: One or more required HTML elements were not found."
        );
        return;
    }

    const itemsUrl = salesOrderSelect.dataset.itemsUrl;

    let currentRequest = null;
    let isLoading = false;

    const originalSaveButtonHtml = saveButton
        ? saveButton.innerHTML
        : "";

    // =====================================
    // Helpers
    // =====================================

    function formatQuantity(value) {
        const number = Number(value);

        return Number.isFinite(number)
            ? number.toFixed(3)
            : "0.000";
    }

    function escapeHtml(value) {
        return String(value ?? "").replace(/[&<>"']/g, function (char) {
            return {
                "&": "&amp;",
                "<": "&lt;",
                ">": "&gt;",
                '"': "&quot;",
                "'": "&#039;"
            }[char];
        });
    }

    function setSaveButtonLoading(loading) {
        if (!saveButton) return;

        saveButton.disabled = loading;

        saveButton.innerHTML = loading
            ? `
                <span class="spinner-border spinner-border-sm"
                      role="status"
                      aria-hidden="true"></span>
                Loading...
              `
            : originalSaveButtonHtml;
    }

    function showMessage(title, message) {
        placeholder.innerHTML = `
            <i class="bi bi-info-circle"></i>
            <h6>${escapeHtml(title)}</h6>
            <p>${escapeHtml(message)}</p>
        `;

        placeholder.style.display = "block";
        tableContainer.style.display = "none";
        itemsFooter.style.display = "none";
    }

    function resetOrderInformation() {
        orderNumber.textContent = "-";
        customerName.textContent = "-";
        summaryOrderNumber.textContent = "-";
    }

    function resetSummary() {
        selectedItemsCount.textContent = "0";
        footerSelectedItemsCount.textContent = "0";
        totalQuantity.textContent = "0.000";

        summaryItemCount.textContent = "0";
        summaryQuantity.textContent = "0.000";
    }

    function resetItems() {
        itemsBody.innerHTML = "";

        resetSummary();

        tableContainer.style.display = "none";
        itemsFooter.style.display = "none";
    }

    function resetValidationMessages() {
        itemsBody.querySelectorAll(".sales-validation-message")
            .forEach(message => {
                message.textContent = "";
            });

        itemsBody.querySelectorAll(".delivery-quantity-input")
            .forEach(input => {
                input.classList.remove("is-invalid");
            });
    }

    function addHiddenInput(parent, name, value) {
        const input = document.createElement("input");

        input.type = "hidden";
        input.name = name;
        input.value = value ?? "";

        parent.appendChild(input);
    }

    function getNumber(value) {
        const number = Number(value);

        return Number.isFinite(number) ? number : 0;
    }

    // =====================================
    // Build Product Row
    // =====================================

    function createItemRow(item, index) {

        const row = document.createElement("tr");

        row.className = "delivery-item-row";

        const orderedQuantity = getNumber(item.orderedQuantity);
        const allocatedQuantity = getNumber(
            item.previouslyAllocatedQuantity
        );
        const remainingQuantity = getNumber(item.remainingQuantity);

        const suggestedQuantity = getNumber(item.suggestedQuantity);
        const availableReservedQuantity = getNumber(
            item.availableReservedQuantity
        );

        // Use suggested quantity as the default maximum.
        // Fall back to available reserved quantity if suggestion is absent.
        const maximumQuantity = suggestedQuantity > 0
            ? suggestedQuantity
            : availableReservedQuantity;

        const defaultQuantity = maximumQuantity > 0
            ? maximumQuantity
            : 0;

        // Product cell
        const productCell = document.createElement("td");

        addHiddenInput(
            productCell,
            `Items[${index}].SalesOrderItemId`,
            item.salesOrderItemId
        );

        addHiddenInput(
            productCell,
            `Items[${index}].ProductId`,
            item.productId
        );

        addHiddenInput(
            productCell,
            `Items[${index}].ProductName`,
            item.productName
        );

        const productNameElement = document.createElement("strong");

        productNameElement.textContent = item.productName || "-";

        productCell.appendChild(productNameElement);

        // SKU cell
        const skuCell = document.createElement("td");

        skuCell.textContent = item.sku || "-";

        addHiddenInput(
            skuCell,
            `Items[${index}].SKU`,
            item.sku
        );

        // Ordered quantity cell
        const orderedCell = document.createElement("td");

        orderedCell.textContent = formatQuantity(orderedQuantity);

        addHiddenInput(
            orderedCell,
            `Items[${index}].OrderedQuantity`,
            orderedQuantity
        );

        // Previously allocated quantity cell
        const allocatedCell = document.createElement("td");

        allocatedCell.textContent = formatQuantity(allocatedQuantity);

        addHiddenInput(
            allocatedCell,
            `Items[${index}].PreviouslyAllocatedQuantity`,
            allocatedQuantity
        );

        // Remaining quantity cell
        const remainingCell = document.createElement("td");

        const remainingElement = document.createElement("strong");

        remainingElement.className = "delivery-remaining";
        remainingElement.textContent = formatQuantity(remainingQuantity);

        remainingCell.appendChild(remainingElement);

        addHiddenInput(
            remainingCell,
            `Items[${index}].RemainingQuantity`,
            remainingQuantity
        );

        // Delivery quantity cell
        const quantityCell = document.createElement("td");

        const quantityInput = document.createElement("input");

        quantityInput.type = "number";
        quantityInput.name = `Items[${index}].Quantity`;

        quantityInput.value = defaultQuantity > 0
            ? formatQuantity(defaultQuantity)
            : "";

        quantityInput.min = "0";
        quantityInput.max = String(maximumQuantity);
        quantityInput.step = "0.001";

        quantityInput.className =
            "sales-form-control delivery-quantity-input";

        quantityInput.dataset.maximum = String(maximumQuantity);

        quantityInput.placeholder = "0.000";

        quantityInput.setAttribute(
            "aria-label",
            `Delivery quantity for ${item.productName || "product"}`
        );

        const validationMessage = document.createElement("span");

        validationMessage.className = "sales-validation-message";

        quantityCell.append(
            quantityInput,
            validationMessage
        );

        row.append(
            productCell,
            skuCell,
            orderedCell,
            allocatedCell,
            remainingCell,
            quantityCell
        );

        return row;
    }

    // =====================================
    // Update Overview
    // =====================================

    function updateOverview() {

        const rows = itemsBody.querySelectorAll(".delivery-item-row");

        let itemCount = 0;
        let quantitySum = 0;

        rows.forEach(function (row) {

            const input = row.querySelector(".delivery-quantity-input");

            if (!input) return;

            const rawValue = input.value.trim();

            if (rawValue === "") return;

            const quantity = Number(rawValue);

            if (Number.isFinite(quantity) && quantity > 0) {
                itemCount++;
                quantitySum += quantity;
            }
        });

        selectedItemsCount.textContent = String(itemCount);
        footerSelectedItemsCount.textContent = String(itemCount);
        totalQuantity.textContent = formatQuantity(quantitySum);

        summaryItemCount.textContent = String(itemCount);
        summaryQuantity.textContent = formatQuantity(quantitySum);
    }

    // =====================================
    // API Response Handling
    // =====================================

    async function readApiResponse(response) {

        const responseText = await response.text();

        if (!response.ok) {

            let errorMessage = `Request failed with status ${response.status}.`;

            try {
                const errorData = JSON.parse(responseText);

                errorMessage =
                    errorData.message ||
                    errorData.error ||
                    errorData.title ||
                    errorMessage;

            } catch {
                // Response was not JSON.
                // Keep the HTTP status as the main error.
            }

            throw new Error(errorMessage);
        }

        if (!responseText.trim()) {
            throw new Error("The server returned an empty response.");
        }

        let data;

        try {
            data = JSON.parse(responseText);
        } catch {
            console.error(
                "Invalid API response. Expected JSON but received:",
                responseText.substring(0, 1000)
            );

            throw new Error(
                "The server response is not valid JSON. Check the API endpoint."
            );
        }

        if (!data || typeof data !== "object") {
            throw new Error("The server returned an invalid response.");
        }

        if (data.success === false) {
            throw new Error(
                data.message || "The server could not load sales order items."
            );
        }

        return data;
    }

    // =====================================
    // Load Sales Order Items
    // =====================================

    async function loadSalesOrderItems() {

        const salesOrderId = salesOrderSelect.value;
        const warehouseId = warehouseSelect.value;

        // Cancel the previous request if it is still running.
        if (currentRequest) {
            currentRequest.abort();
            currentRequest = null;
        }

        resetItems();
        resetOrderInformation();
        resetValidationMessages();

        setSaveButtonLoading(false);

        if (!salesOrderId) {
            isLoading = false;

            showMessage(
                "Select a Sales Order",
                "Choose a sales order to display its available items."
            );

            return;
        }

        if (!warehouseId) {
            isLoading = false;

            showMessage(
                "Select a Warehouse",
                "Choose a warehouse to load the available reserved quantities."
            );

            return;
        }

        if (!itemsUrl) {
            isLoading = false;

            showMessage(
                "Configuration Error",
                "The Sales Order items URL is missing. Check the data-items-url attribute."
            );

            console.error(
                "Delivery Create: Missing data-items-url on salesOrderSelect."
            );

            return;
        }

        isLoading = true;

        setSaveButtonLoading(true);

        placeholder.innerHTML = `
            <i class="bi bi-arrow-repeat"></i>
            <h6>Loading Items</h6>
            <p>Please wait while we load the sales order items.</p>
        `;

        placeholder.style.display = "block";

        const controller = new AbortController();

        currentRequest = controller;

        try {

            const url = new URL(itemsUrl, window.location.origin);

            url.searchParams.set("salesOrderId", salesOrderId);
            url.searchParams.set("warehouseId", warehouseId);

            const response = await fetch(url.toString(), {
                method: "GET",
                headers: {
                    "Accept": "application/json",
                    "X-Requested-With": "XMLHttpRequest"
                },
                credentials: "same-origin",
                signal: controller.signal
            });

            const data = await readApiResponse(response);

            // Ignore a result if the user changed the selections
            // while this request was running.
            if (
                salesOrderSelect.value !== salesOrderId ||
                warehouseSelect.value !== warehouseId
            ) {
                return;
            }

            // Update order information.
            orderNumber.textContent = data.orderNumber || "-";
            customerName.textContent = data.customerName || "-";

            summaryOrderNumber.textContent = data.orderNumber || "-";

            if (!Array.isArray(data.items)) {
                throw new Error(
                    "Invalid API response: the items property must be an array."
                );
            }

            if (data.items.length === 0) {

                showMessage(
                    "No Available Items",
                    "This sales order has no remaining reserved quantities in the selected warehouse."
                );

                return;
            }

            data.items.forEach(function (item, index) {

                if (!item || typeof item !== "object") {
                    console.warn("Invalid sales order item:", item);
                    return;
                }

                const row = createItemRow(item, index);

                itemsBody.appendChild(row);
            });

            if (itemsBody.children.length === 0) {

                showMessage(
                    "No Valid Items",
                    "The server did not return any valid sales order items."
                );

                return;
            }

            placeholder.style.display = "none";

            tableContainer.style.display = "block";
            itemsFooter.style.display = "flex";

            updateOverview();

        } catch (error) {

            if (error.name === "AbortError") {
                return;
            }

            console.error("Delivery items loading error:", error);

            showMessage(
                "Unable to Load Items",
                error.message || "An unexpected error occurred while loading items."
            );

        } finally {

            // Only the latest request is allowed to update loading state.
            if (currentRequest === controller) {

                currentRequest = null;

                isLoading = false;

                setSaveButtonLoading(false);
            }
        }
    }

    // =====================================
    // Events
    // =====================================

    salesOrderSelect.addEventListener("change", function () {
        loadSalesOrderItems();
    });

    warehouseSelect.addEventListener("change", function () {
        loadSalesOrderItems();
    });

    itemsBody.addEventListener("input", function (event) {

        const input = event.target;

        if (!input.classList.contains("delivery-quantity-input")) {
            return;
        }

        const maximum = getNumber(input.dataset.maximum);
        const rawValue = input.value.trim();

        const message = input.parentElement.querySelector(
            ".sales-validation-message"
        );

        if (message) {
            message.textContent = "";
        }

        input.classList.remove("is-invalid");

        if (rawValue === "") {
            updateOverview();
            return;
        }

        const quantity = Number(rawValue);

        if (!Number.isFinite(quantity)) {
            updateOverview();
            return;
        }

        if (quantity > maximum) {
            input.value = String(maximum);

            if (message) {
                message.textContent =
                    "Quantity cannot exceed the available reserved quantity.";
            }
        }

        updateOverview();
    });

    // =====================================
    // Form Validation
    // =====================================

    form.addEventListener("submit", function (event) {

        if (isLoading) {
            event.preventDefault();

            alert("Please wait until sales order items finish loading.");

            return;
        }

        if (!salesOrderSelect.value || !warehouseSelect.value) {

            event.preventDefault();

            alert("Please select a sales order and warehouse.");

            return;
        }

        const rows = itemsBody.querySelectorAll(".delivery-item-row");

        let hasValidItem = false;
        let hasInvalidQuantity = false;

        rows.forEach(function (row) {

            const input = row.querySelector(".delivery-quantity-input");

            if (!input) return;

            const message = input.parentElement.querySelector(
                ".sales-validation-message"
            );

            if (message) {
                message.textContent = "";
            }

            input.classList.remove("is-invalid");

            const rawValue = input.value.trim();

            // Empty or zero means this item will not be included
            // in the delivery.
            if (rawValue === "" || Number(rawValue) === 0) {
                return;
            }

            const quantity = Number(rawValue);
            const maximum = getNumber(input.dataset.maximum);

            let errorMessage = "";

            if (!Number.isFinite(quantity)) {
                errorMessage = "Enter a valid quantity.";
            } else if (quantity < 0) {
                errorMessage = "Quantity cannot be negative.";
            } else if (quantity < 0.001) {
                errorMessage = "Quantity must be at least 0.001.";
            } else if (quantity > maximum) {
                errorMessage =
                    "Quantity exceeds the available reserved quantity.";
            }

            if (errorMessage) {

                hasInvalidQuantity = true;

                input.classList.add("is-invalid");

                if (message) {
                    message.textContent = errorMessage;
                }

                return;
            }

            hasValidItem = true;
        });

        if (rows.length === 0 || !hasValidItem || hasInvalidQuantity) {

            event.preventDefault();

            if (!hasValidItem && !hasInvalidQuantity) {
                alert("Enter a delivery quantity for at least one item.");
            } else if (hasInvalidQuantity) {
                alert("Please correct the invalid delivery quantities.");
            }

            return;
        }

        // Prevent double submission.
        setSaveButtonLoading(true);

        if (saveButton) {
            saveButton.innerHTML = `
                <span class="spinner-border spinner-border-sm"
                      role="status"
                      aria-hidden="true"></span>
                Creating Delivery...
            `;
        }
    });

    // =====================================
    // Initial Page Load
    // =====================================

    resetItems();
    resetOrderInformation();

    if (salesOrderSelect.value && warehouseSelect.value) {

        loadSalesOrderItems();

    } else if (salesOrderSelect.value) {

        showMessage(
            "Select a Warehouse",
            "Choose a warehouse to load the available reserved quantities."
        );

    } else {

        showMessage(
            "Select a Sales Order",
            "Choose a sales order to display its available items."
        );
    }

});
