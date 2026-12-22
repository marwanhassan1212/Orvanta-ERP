
(function () {
    "use strict";

    document.addEventListener("DOMContentLoaded", function () {

        // ==========================================
        // DOM ELEMENTS
        // ==========================================

        const formElement = document.getElementById("purchaseOrderForm");
        const itemsContainerElement = document.getElementById("purchaseItemsContainer");
        const itemTemplateElement = document.getElementById("purchaseItemTemplate");
        const addItemButtonElement = document.getElementById("addPurchaseItem");

        const supplierSearchElement = document.getElementById("supplierSearch");
        const supplierIdElement = document.getElementById("SupplierId");
        const supplierResultsElement = document.getElementById("supplierResults");
        const selectedSupplierElement = document.getElementById("selectedSupplier");
        const selectedSupplierNameElement = document.getElementById("selectedSupplierName");
        const clearSupplierButtonElement = document.getElementById("clearSupplier");

        const subtotalElement = document.getElementById("purchaseSubTotal");
        const discountTotalElement = document.getElementById("purchaseTotalDiscount");
        const grandTotalElement = document.getElementById("purchaseTotalAmount");

        const itemsErrorElement = document.getElementById("purchaseItemsError");
        const validationSummaryElement = document.querySelector(
            ".purchase-validation-summary"
        );

        // ==========================================
        // ELEMENT VALIDATION
        // ==========================================

        if (
            !(formElement instanceof HTMLFormElement) ||
            !(itemsContainerElement instanceof HTMLElement) ||
            !(itemTemplateElement instanceof HTMLTemplateElement) ||
            !(addItemButtonElement instanceof HTMLButtonElement) ||
            !(supplierSearchElement instanceof HTMLInputElement) ||
            !(supplierIdElement instanceof HTMLInputElement) ||
            !(supplierResultsElement instanceof HTMLElement) ||
            !(selectedSupplierElement instanceof HTMLElement) ||
            !(selectedSupplierNameElement instanceof HTMLElement) ||
            !(clearSupplierButtonElement instanceof HTMLButtonElement) ||
            !(subtotalElement instanceof HTMLElement) ||
            !(discountTotalElement instanceof HTMLElement) ||
            !(grandTotalElement instanceof HTMLElement) ||
            !(itemsErrorElement instanceof HTMLElement)
        ) {
            console.error("Purchase Order Create: Required elements are missing.");
            return;
        }

        const form = formElement;
        const itemsContainer = itemsContainerElement;
        const itemTemplate = itemTemplateElement;
        const addItemButton = addItemButtonElement;

        const supplierSearch = supplierSearchElement;
        const supplierId = supplierIdElement;
        const supplierResults = supplierResultsElement;
        const selectedSupplier = selectedSupplierElement;
        const selectedSupplierName = selectedSupplierNameElement;
        const clearSupplierButton = clearSupplierButtonElement;

        const subtotalOutput = subtotalElement;
        const discountOutput = discountTotalElement;
        const grandTotalOutput = grandTotalElement;

        const itemsError = itemsErrorElement;

        const validationSummary =
            validationSummaryElement instanceof HTMLElement
                ? validationSummaryElement
                : null;

        // ==========================================
        // API URLS
        // ==========================================

        const productSearchUrl = form.dataset.productSearchUrl;
        const supplierSearchUrl = form.dataset.supplierSearchUrl;

        if (!productSearchUrl || !supplierSearchUrl) {
            console.error("Purchase Order Create: Search URLs are missing.");
            return;
        }

        // ==========================================
        // STATE
        // ==========================================

        let nextItemIndex = 0;

        let supplierSearchTimer = null;
        let supplierSearchController = null;

        const productSearchTimers = new WeakMap();
        const productSearchControllers = new WeakMap();

        // ==========================================
        // HELPERS
        // ==========================================

        function getProperty(object, camelCase, pascalCase) {

            return object?.[camelCase] ?? object?.[pascalCase];

        }

        function formatAmount(amount) {

            const safeAmount = Number.isFinite(amount) ? amount : 0;

            return safeAmount.toLocaleString("en-US", {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            });

        }

        function getItems() {

            return Array.from(
                itemsContainer.querySelectorAll(".purchase-item-card")
            );

        }

        function getInput(item, selector) {

            const input = item.querySelector(selector);

            return input instanceof HTMLInputElement ? input : null;

        }

        function getInputValue(item, selector) {

            const input = getInput(item, selector);

            if (!input || input.value.trim() === "") {
                return 0;
            }

            const value = Number(input.value);

            return Number.isFinite(value) ? value : 0;

        }

        function showMessage(container, message) {

            if (!container) return;

            container.replaceChildren();

            const messageElement = document.createElement("div");

            messageElement.className = "sales-search-empty";
            messageElement.textContent = message;

            container.appendChild(messageElement);

            container.hidden = false;
            container.classList.add("show");
        }

        function hideResults(container) {

            if (!container) return;

            container.classList.remove("show");
            container.hidden = true;
            container.replaceChildren();
        }

        // ==========================================
        // API REQUEST
        // ==========================================

        async function fetchSearchResults(url, term, controller) {

            const searchUrl = new URL(url, window.location.origin);

            searchUrl.searchParams.set("term", term);

            const response = await fetch(searchUrl, {
                method: "GET",
                headers: {
                    "Accept": "application/json"
                },
                signal: controller.signal
            });

            if (!response.ok) {
                throw new Error("Search request failed.");
            }

            const data = await response.json();

            if (!Array.isArray(data)) {
                throw new Error("Invalid search response.");
            }

            return data;

        }

        // ==========================================
        // SUPPLIER SEARCH
        // ==========================================

        function clearSupplierSelection() {

            supplierId.value = "";

            selectedSupplier.hidden = true;
            selectedSupplierName.textContent = "";

        }

        function renderSupplierResults(suppliers) {

            supplierResults.replaceChildren();

            if (!suppliers.length) {

                showMessage(
                    supplierResults,
                    "No matching suppliers found."
                );

                return;

            }

            suppliers.forEach(function (supplier) {

                const id = getProperty(supplier, "id", "Id");
                const name = getProperty(supplier, "name", "Name");
                const email = getProperty(supplier, "email", "Email");
                const phone = getProperty(supplier, "phone", "Phone");

                if (!id || !name) {
                    return;
                }

                const button = document.createElement("button");

                button.type = "button";
                button.className = "purchase-supplier-result";

                const info = document.createElement("div");
                info.className = "purchase-supplier-result-info";

                const nameElement = document.createElement("span");
                nameElement.className = "purchase-supplier-result-name";
                nameElement.textContent = name;

                const detailsElement = document.createElement("span");
                detailsElement.className = "purchase-supplier-result-details";

                const details = [];

                if (email) {
                    details.push(email);
                }

                if (phone) {
                    details.push(phone);
                }

                detailsElement.textContent =
                    details.length ? details.join(" | ") : "No contact information";

                info.appendChild(nameElement);
                info.appendChild(detailsElement);

                const icon = document.createElement("i");
                icon.className = "bi bi-arrow-right";

                button.appendChild(info);
                button.appendChild(icon);

                button.addEventListener("click", function () {

                    supplierId.value = String(id);

                    supplierSearch.value = name;

                    selectedSupplierName.textContent = name;
                    selectedSupplier.hidden = false;

                    supplierSearch.classList.remove("input-validation-error");

                    hideResults(supplierResults);

                });

                supplierResults.appendChild(button);

            });

            supplierResults.hidden = false;

        }

        async function searchSuppliers(term) {

            if (supplierSearchController) {
                supplierSearchController.abort();
            }

            const controller = new AbortController();

            supplierSearchController = controller;

            showMessage(supplierResults, "Searching suppliers...");

            try {

                const suppliers = await fetchSearchResults(
                    supplierSearchUrl,
                    term,
                    controller
                );

                // Ignore old search results.
                if (supplierSearch.value.trim() !== term) {
                    return;
                }

                renderSupplierResults(suppliers);

            } catch (error) {

                if (error.name === "AbortError") {
                    return;
                }

                console.error("Supplier search error:", error);

                showMessage(
                    supplierResults,
                    "Unable to search suppliers. Please try again."
                );

            }

        }

        supplierSearch.addEventListener("input", function () {

            const term = supplierSearch.value.trim();

            // Any change invalidates the previous supplier selection.
            clearSupplierSelection();

            supplierSearch.classList.remove("input-validation-error");

            clearTimeout(supplierSearchTimer);

            if (supplierSearchController) {
                supplierSearchController.abort();
            }

            if (term.length < 2) {

                hideResults(supplierResults);
                return;

            }

            supplierSearchTimer = setTimeout(function () {

                searchSuppliers(term);

            }, 300);

        });

        clearSupplierButton.addEventListener("click", function () {

            clearSupplierSelection();

            supplierSearch.value = "";

            supplierSearch.focus();

        });

        // ==========================================
        // PURCHASE ITEM MANAGEMENT
        // ==========================================

        function addPurchaseItem() {

            const itemHtml = itemTemplate.innerHTML.replace(
                /__index__/g,
                String(nextItemIndex)
            );

            const wrapper = document.createElement("div");

            wrapper.innerHTML = itemHtml.trim();

            const newItem = wrapper.firstElementChild;

            if (
                !(newItem instanceof HTMLElement) ||
                !newItem.classList.contains("purchase-item-card")
            ) {
                console.error("Unable to create purchase item.");
                return;
            }

            itemsContainer.appendChild(newItem);

            nextItemIndex++;

            reindexItems();
            calculateTotals();

            return newItem;

        }

        // ==========================================
        // REINDEX ITEMS
        // ==========================================

        function reindexItems() {

            const items = getItems();

            items.forEach(function (item, index) {

                const title = item.querySelector(
                    ".purchase-item-title strong"
                );

                if (title) {
                    title.textContent = "Purchase Item " + (index + 1);
                }

                // Update input names.
                item.querySelectorAll("[name]").forEach(function (element) {

                    const name = element.getAttribute("name");

                    if (!name) {
                        return;
                    }

                    element.setAttribute(
                        "name",
                        name.replace(
                            /Items\[\d+\]/,
                            `Items[${index}]`
                        )
                    );

                });

                // Update IDs.
                item.querySelectorAll("[id]").forEach(function (element) {

                    const id = element.getAttribute("id");

                    if (!id) {
                        return;
                    }

                    element.setAttribute(
                        "id",
                        id.replace(
                            /Items_\d+_/,
                            `Items_${index}_`
                        )
                    );

                });

                // Update validation message references.
                item.querySelectorAll("[data-valmsg-for]").forEach(function (element) {

                    const fieldName = element.getAttribute("data-valmsg-for");

                    if (!fieldName) {
                        return;
                    }

                    element.setAttribute(
                        "data-valmsg-for",
                        fieldName.replace(
                            /Items\[\d+\]/,
                            `Items[${index}]`
                        )
                    );

                });

                // Update label references.
                item.querySelectorAll("label[for]").forEach(function (label) {

                    const currentFor = label.getAttribute("for");

                    if (!currentFor) {
                        return;
                    }

                    label.setAttribute(
                        "for",
                        currentFor.replace(
                            /Items_\d+_/,
                            `Items_${index}_`
                        )
                    );

                });

            });

        }

        // ==========================================
        // PRODUCT SEARCH
        // ==========================================

        function getProductId(product) {

            return getProperty(product, "id", "Id");

        }

        function getProductName(product) {

            return getProperty(product, "name", "Name");

        }

        function getProductSku(product) {

            return getProperty(product, "sku", "SKU");

        }

        function getProductCostPrice(product) {

            return Number(
                getProperty(product, "costPrice", "CostPrice")
            );

        }

        function renderProductResults(item, products) {

            const resultsContainer = item.querySelector(
                ".purchase-product-results"
            );

            if (!(resultsContainer instanceof HTMLElement)) {
                return;
            }

            resultsContainer.replaceChildren();

            if (!products.length) {

                showMessage(
                    resultsContainer,
                    "No matching products found."
                );

                return;

            }

            products.forEach(function (product) {

                const id = getProductId(product);
                const name = getProductName(product);
                const sku = getProductSku(product);
                const costPrice = getProductCostPrice(product);

                if (
                    id === null ||
                    id === undefined ||
                    !name ||
                    !Number.isFinite(costPrice)
                ) {
                    return;
                }

                const button = document.createElement("button");

                button.type = "button";
                button.className = "purchase-product-result";

                // Store the selected product information.
                button.dataset.productId = String(id);
                button.dataset.productName = String(name);
                button.dataset.productSku = String(sku ?? "");
                button.dataset.productPrice = String(costPrice);

                const info = document.createElement("div");

                info.className = "purchase-product-result-info";

                const nameElement = document.createElement("span");

                nameElement.className = "purchase-product-result-name";
                nameElement.textContent = name;

                const skuElement = document.createElement("span");

                skuElement.className = "purchase-product-result-sku";
                skuElement.textContent = "SKU: " + (sku || "N/A");

                info.appendChild(nameElement);
                info.appendChild(skuElement);

                const priceElement = document.createElement("span");

                priceElement.className = "purchase-product-result-price";

                priceElement.textContent =
                    formatAmount(costPrice) + " EGP";

                button.appendChild(info);
                button.appendChild(priceElement);

                resultsContainer.appendChild(button);

            });

            if (!resultsContainer.children.length) {

                showMessage(
                    resultsContainer,
                    "No valid products found."
                );

                return;

            }

            resultsContainer.hidden = false;

        }

        async function searchProducts(item, term) {

            const searchInput = item.querySelector(
                ".purchase-product-search-input"
            );

            const resultsContainer = item.querySelector(
                ".purchase-product-results"
            );

            if (
                !(searchInput instanceof HTMLInputElement) ||
                !(resultsContainer instanceof HTMLElement)
            ) {
                return;
            }

            const previousController = productSearchControllers.get(searchInput);

            if (previousController) {
                previousController.abort();
            }

            const controller = new AbortController();

            productSearchControllers.set(searchInput, controller);

            showMessage(
                resultsContainer,
                "Searching products..."
            );

            try {

                const products = await fetchSearchResults(
                    productSearchUrl,
                    term,
                    controller
                );

                // Ignore outdated responses.
                if (
                    !item.isConnected ||
                    searchInput.value.trim() !== term
                ) {
                    return;
                }

                renderProductResults(item, products);

            } catch (error) {

                if (error.name === "AbortError") {
                    return;
                }

                console.error("Product search error:", error);

                showMessage(
                    resultsContainer,
                    "Unable to search products. Please try again."
                );

            }

        }

        function handleProductSearch(searchInput) {

            const item = searchInput.closest(".purchase-item-card");

            if (!item) {
                return;
            }

            const productIdInput = getInput(
                item,
                ".purchase-product-id"
            );

            const unitPriceInput = getInput(
                item,
                '[name$=".UnitPrice"]'
            );

            const resultsContainer = item.querySelector(
                ".purchase-product-results"
            );

            if (
                !productIdInput ||
                !unitPriceInput ||
                !(resultsContainer instanceof HTMLElement)
            ) {
                return;
            }

            // Editing the search field invalidates the previous selection.
            productIdInput.value = "";
            unitPriceInput.value = "";

            searchInput.classList.remove("input-validation-error");
            productIdInput.classList.remove("input-validation-error");

            const validationMessage = item.querySelector(
                '[data-valmsg-for$=".ProductId"]'
            );

            if (validationMessage) {
                validationMessage.textContent = "";
            }

            calculateTotals();

            const term = searchInput.value.trim();

            const existingTimer = productSearchTimers.get(searchInput);

            if (existingTimer) {
                clearTimeout(existingTimer);
            }

            const existingController = productSearchControllers.get(searchInput);

            if (existingController) {
                existingController.abort();
            }

            if (term.length < 2) {

                hideResults(resultsContainer);
                return;

            }

            const timer = setTimeout(function () {

                searchProducts(item, term);

            }, 300);

            productSearchTimers.set(searchInput, timer);

        }

        // ==========================================
        // PRODUCT SELECTION
        // ==========================================

        function selectProduct(resultButton) {

            const item = resultButton.closest(".purchase-item-card");

            if (!item) {
                return;
            }

            const searchInput = getInput(
                item,
                ".purchase-product-search-input"
            );

            const productIdInput = getInput(
                item,
                ".purchase-product-id"
            );

            const unitPriceInput = getInput(
                item,
                '[name$=".UnitPrice"]'
            );

            if (
                !searchInput ||
                !productIdInput ||
                !unitPriceInput
            ) {
                return;
            }

            const productId = resultButton.dataset.productId;
            const productName = resultButton.dataset.productName;
            const productSku = resultButton.dataset.productSku;
            const productPrice = Number(resultButton.dataset.productPrice);

            if (
                !productId ||
                !Number.isFinite(productPrice) ||
                productPrice <= 0
            ) {
                return;
            }

            // Prevent duplicate products.
            const duplicate = getItems().some(function (otherItem) {

                if (otherItem === item) {
                    return false;
                }

                const otherProductId = getInput(
                    otherItem,
                    ".purchase-product-id"
                );

                return otherProductId &&
                    otherProductId.value === String(productId);

            });

            if (duplicate) {

                showMessage(
                    item.querySelector(".purchase-product-results"),
                    "This product has already been added to the purchase order."
                );

                return;

            }

            // Set ProductId.
            productIdInput.value = String(productId);

            // Display selected product.
            searchInput.value = productName +
                (productSku ? " (" + productSku + ")" : "");

            // Automatically fill CostPrice.
            unitPriceInput.value = productPrice.toFixed(2);

            // Clear validation.
            clearProductError(item);

            hideResults(
                item.querySelector(".purchase-product-results")
            );

            calculateTotals();

        }

        // ==========================================
        // VALIDATION HELPERS
        // ==========================================

        function clearProductError(item) {

            const searchInput = getInput(
                item,
                ".purchase-product-search-input"
            );

            const productIdInput = getInput(
                item,
                ".purchase-product-id"
            );

            const message = item.querySelector(
                '[data-valmsg-for$=".ProductId"]'
            );

            if (searchInput) {
                searchInput.classList.remove("input-validation-error");
            }

            if (productIdInput) {
                productIdInput.classList.remove("input-validation-error");
            }

            if (message) {
                message.textContent = "";
            }

        }

        function showProductError(item, errorMessage) {

            const searchInput = getInput(
                item,
                ".purchase-product-search-input"
            );

            const productIdInput = getInput(
                item,
                ".purchase-product-id"
            );

            const message = item.querySelector(
                '[data-valmsg-for$=".ProductId"]'
            );

            if (searchInput) {
                searchInput.classList.add("input-validation-error");
            }

            if (productIdInput) {
                productIdInput.classList.add("input-validation-error");
            }

            if (message) {
                message.textContent = errorMessage;
            }

        }

        function showFieldError(input, messageElement, message) {

            input.classList.add("input-validation-error");

            if (messageElement) {
                messageElement.textContent = message;
            }

        }

        function clearFieldError(input, messageElement) {

            input.classList.remove("input-validation-error");

            if (messageElement) {
                messageElement.textContent = "";
            }

        }

        // ==========================================
        // ITEM VALIDATION
        // ==========================================

        function validateItems() {

            let isValid = true;

            const items = getItems();

            itemsError.hidden = items.length > 0;

            if (validationSummary) {
                validationSummary.replaceChildren();
            }

            if (items.length === 0) {

                itemsError.hidden = false;

                isValid = false;

            }

            items.forEach(function (item) {

                const productIdInput = getInput(
                    item,
                    ".purchase-product-id"
                );

                const quantityInput = getInput(
                    item,
                    '[name$=".Quantity"]'
                );

                const priceInput = getInput(
                    item,
                    '[name$=".UnitPrice"]'
                );

                const discountInput = getInput(
                    item,
                    '[name$=".Discount"]'
                );

                if (
                    !productIdInput ||
                    !quantityInput ||
                    !priceInput ||
                    !discountInput
                ) {
                    isValid = false;
                    return;
                }

                const quantityMessage = item.querySelector(
                    '[data-valmsg-for$=".Quantity"]'
                );

                const priceMessage = item.querySelector(
                    '[data-valmsg-for$=".UnitPrice"]'
                );

                const discountMessage = item.querySelector(
                    '[data-valmsg-for$=".Discount"]'
                );

                clearProductError(item);

                clearFieldError(quantityInput, quantityMessage);
                clearFieldError(priceInput, priceMessage);
                clearFieldError(discountInput, discountMessage);

                // Product selection.
                if (!productIdInput.value) {

                    showProductError(
                        item,
                        "Please search and select a product."
                    );

                    isValid = false;

                }

                const quantity = Number(quantityInput.value);
                const unitPrice = Number(priceInput.value);
                const discount = Number(discountInput.value);

                const quantityValid =
                    Number.isFinite(quantity) &&
                    quantity >= 0.001 &&
                    quantity <= 999999999;

                const priceValid =
                    Number.isFinite(unitPrice) &&
                    unitPrice >= 0.01 &&
                    unitPrice <= 999999999;

                const discountValid =
                    Number.isFinite(discount) &&
                    discount >= 0 &&
                    discount <= 999999999;

                if (!quantityValid) {

                    showFieldError(
                        quantityInput,
                        quantityMessage,
                        "Quantity must be greater than zero."
                    );

                    isValid = false;

                }

                if (!priceValid) {

                    showFieldError(
                        priceInput,
                        priceMessage,
                        "Unit price must be greater than zero."
                    );

                    isValid = false;

                }

                if (!discountValid) {

                    showFieldError(
                        discountInput,
                        discountMessage,
                        "Discount cannot be negative."
                    );

                    isValid = false;

                } else if (
                    quantityValid &&
                    priceValid &&
                    discount > quantity * unitPrice
                ) {

                    showFieldError(
                        discountInput,
                        discountMessage,
                        "Discount cannot exceed the item subtotal."
                    );

                    isValid = false;

                }

            });

            return isValid;

        }

        // ==========================================
        // CALCULATIONS
        // ==========================================

        function calculateItem(item) {

            const quantity = getInputValue(
                item,
                '[name$=".Quantity"]'
            );

            const unitPrice = getInputValue(
                item,
                '[name$=".UnitPrice"]'
            );

            const discount = getInputValue(
                item,
                '[name$=".Discount"]'
            );

            const lineSubtotal = quantity * unitPrice;

            const lineTotal = Math.max(
                0,
                lineSubtotal - discount
            );

            const lineTotalElement = item.querySelector(
                ".purchase-item-line-total"
            );

            if (lineTotalElement) {

                lineTotalElement.textContent =
                    formatAmount(lineTotal);

            }

            return {
                subtotal: lineSubtotal,
                discount: discount,
                total: lineTotal
            };

        }

        function calculateTotals() {

            let subtotal = 0;
            let totalDiscount = 0;
            let grandTotal = 0;

            getItems().forEach(function (item) {

                const result = calculateItem(item);

                subtotal += result.subtotal;
                totalDiscount += result.discount;
                grandTotal += result.total;

            });

            subtotalOutput.textContent = formatAmount(subtotal);

            discountOutput.textContent =
                formatAmount(totalDiscount);

            grandTotalOutput.textContent =
                formatAmount(grandTotal);

        }

        // ==========================================
        // DYNAMIC VALIDATION
        // ==========================================

        function refreshUnobtrusiveValidation() {

            if (
                !window.jQuery ||
                !window.jQuery.validator ||
                !window.jQuery.validator.unobtrusive
            ) {
                return;
            }

            const $form = window.jQuery(form);

            $form.removeData("validator");
            $form.removeData("unobtrusiveValidation");

            window.jQuery.validator.unobtrusive.parse($form);

        }

        // ==========================================
        // EVENT: ADD ITEM
        // ==========================================

        addItemButton.addEventListener("click", function () {

            const newItem = addPurchaseItem();

            if (newItem) {

                refreshUnobtrusiveValidation();

                const searchInput = newItem.querySelector(
                    ".purchase-product-search-input"
                );

                if (searchInput) {
                    searchInput.focus();
                }

            }

        });

        // ==========================================
        // EVENT: PRODUCT SEARCH INPUT
        // ==========================================

        itemsContainer.addEventListener("input", function (event) {

            if (!(event.target instanceof HTMLInputElement)) {
                return;
            }

            if (
                event.target.matches(".purchase-product-search-input")
            ) {

                handleProductSearch(event.target);

            }

        });

        // ==========================================
        // EVENT: PRODUCT SELECTION / REMOVE ITEM
        // ==========================================

        itemsContainer.addEventListener("click", function (event) {

            if (!(event.target instanceof Element)) {
                return;
            }

            // Product selection.
            const resultButton = event.target.closest(
                ".purchase-product-result"
            );

            if (resultButton) {

                selectProduct(resultButton);
                return;

            }

            // Remove item.
            const removeButton = event.target.closest(
                ".purchase-remove-item-btn"
            );

            if (!removeButton) {
                return;
            }

            const item = removeButton.closest(
                ".purchase-item-card"
            );

            if (!item || !itemsContainer.contains(item)) {
                return;
            }

            // Cancel pending requests.
            const searchInput = getInput(
                item,
                ".purchase-product-search-input"
            );

            if (searchInput) {

                const timer = productSearchTimers.get(searchInput);

                if (timer) {
                    clearTimeout(timer);
                }

                const controller = productSearchControllers.get(searchInput);

                if (controller) {
                    controller.abort();
                }

            }

            item.remove();

            reindexItems();
            calculateTotals();

            itemsError.hidden = getItems().length > 0;

            refreshUnobtrusiveValidation();

        });

        // ==========================================
        // EVENT: CALCULATION INPUTS
        // ==========================================

        itemsContainer.addEventListener("input", function (event) {

            if (!(event.target instanceof HTMLInputElement)) {
                return;
            }

            if (
                event.target.matches(".purchase-calculation-input")
            ) {

                calculateTotals();

            }

        });

        // ==========================================
        // EVENT: CLOSE SEARCH RESULTS
        // ==========================================

        document.addEventListener("click", function (event) {

            if (!(event.target instanceof Element)) {
                return;
            }

            if (!event.target.closest(".purchase-product-search")) {

                getItems().forEach(function (item) {

                    const results = item.querySelector(
                        ".purchase-product-results"
                    );

                    if (results) {
                        hideResults(results);
                    }

                });

            }

            if (!event.target.closest(".purchase-supplier-search")) {

                hideResults(supplierResults);

            }

        });

        // ==========================================
        // FORM SUBMISSION
        // ==========================================

        form.addEventListener("submit", function (event) {

            reindexItems();

            let isValid = true;

            // Supplier validation.
            if (!supplierId.value) {

                supplierSearch.classList.add("input-validation-error");

                isValid = false;

            } else {

                supplierSearch.classList.remove("input-validation-error");

            }

            // Purchase items validation.
            if (!validateItems()) {
                isValid = false;
            }

            if (!isValid) {

                event.preventDefault();

                const firstInvalidInput = form.querySelector(
                    ".input-validation-error"
                );

                if (firstInvalidInput) {

                    firstInvalidInput.scrollIntoView({
                        behavior: "smooth",
                        block: "center"
                    });

                    if (typeof firstInvalidInput.focus === "function") {
                        firstInvalidInput.focus();
                    }

                }

                return;

            }

            calculateTotals();

        });

        // ==========================================
        // INITIALIZATION
        // ==========================================

        addPurchaseItem();

        calculateTotals();

        refreshUnobtrusiveValidation();

    });

})();
