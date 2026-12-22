
document.addEventListener("DOMContentLoaded", function () {

    // ==============================
    // DOM Elements
    // ==============================

    const form = document.getElementById("salesOrderForm");

    const itemsContainer = document.getElementById("orderItemsBody");
    const addItemButton = document.getElementById("addOrderItem");
    const itemTemplate = document.getElementById("orderItemTemplate");

    const customerSearch = document.getElementById("customerSearch");
    const customerId = document.getElementById("CustomerId");
    const customerResults = document.getElementById("customerSearchResults");
    const selectedCustomerInfo = document.getElementById("selectedCustomerInfo");
    const selectedCustomerName = document.getElementById("selectedCustomerName");
    const clearCustomerButton = document.getElementById("clearCustomer");

    const itemCount = document.getElementById("itemCount");
    const summaryItemCount = document.getElementById("summaryItemCount");
    const summaryQuantity = document.getElementById("summaryQuantity");

    const summarySubtotal = document.getElementById("summarySubtotal");
    const summaryTotalDiscount = document.getElementById("summaryTotalDiscount");
    const summaryTotalAmount = document.getElementById("summaryTotalAmount");

    const orderDiscountInput = document.getElementById("Discount");

    const saveOrderButton = document.getElementById("saveOrderBtn");

    if (
        !form ||
        !itemsContainer ||
        !addItemButton ||
        !itemTemplate ||
        !customerSearch ||
        !customerId ||
        !customerResults ||
        !selectedCustomerInfo
    ) {
        console.error("Sales Order Create: Required elements are missing.");
        return;
    }

    // ==============================
    // API URLs
    // ==============================

    const customerSearchUrl = form.dataset.customerSearchUrl;
    const productSearchUrl = form.dataset.productSearchUrl;

    if (!customerSearchUrl || !productSearchUrl) {
        console.error("Sales Order Create: Search URLs are missing.");
        return;
    }

    // ==============================
    // State
    // ==============================

    let nextIndex = itemsContainer.querySelectorAll(".order-item-row").length;

    let customerSearchTimer = null;
    let customerSearchController = null;

    const productSearchTimers = new WeakMap();
    const productSearchControllers = new WeakMap();

    // ==============================
    // Helpers
    // ==============================

    function getNumber(value) {

        const number = parseFloat(value);

        return Number.isFinite(number) ? number : 0;

    }

    function formatNumber(value) {

        return value.toLocaleString("en-US", {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });

    }

    function formatQuantity(value) {

        return value.toLocaleString("en-US", {
            minimumFractionDigits: 3,
            maximumFractionDigits: 3
        });

    }

    function getProperty(object, camelCase, pascalCase) {

        return object?.[camelCase] ?? object?.[pascalCase];

    }

    function getItems() {

        return itemsContainer.querySelectorAll(".order-item-row");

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

    function getSearchUrl(url, term) {

        const searchUrl = new URL(url, window.location.origin);

        searchUrl.searchParams.set("term", term);

        return searchUrl;

    }

    async function fetchSearchResults(url, term, controller) {

        const response = await fetch(
            getSearchUrl(url, term),
            {
                method: "GET",
                headers: {
                    "Accept": "application/json"
                },
                signal: controller.signal
            }
        );

        if (!response.ok) {
            throw new Error("Search request failed.");
        }

        const data = await response.json();

        if (!Array.isArray(data)) {
            throw new Error("Invalid search response.");
        }

        return data;

    }

    // ==============================
    // Update Item Names and IDs
    // ==============================

    function reindexItems() {

        const items = getItems();

        items.forEach(function (item, index) {

            item.querySelectorAll("[name]").forEach(function (element) {

                element.name = element.name.replace(
                    /Items\[\d+\]/g,
                    `Items[${index}]`
                );

            });

            item.querySelectorAll("[id]").forEach(function (element) {

                element.id = element.id.replace(
                    /Items_\d+__/g,
                    `Items_${index}__`
                );

            });

            item.querySelectorAll("[data-valmsg-for]").forEach(function (element) {

                const fieldName = element.getAttribute("data-valmsg-for");

                if (!fieldName) return;

                element.setAttribute(
                    "data-valmsg-for",
                    fieldName.replace(
                        /Items\[\d+\]/g,
                        `Items[${index}]`
                    )
                );

            });

            item.querySelectorAll("label[for]").forEach(function (label) {

                const currentFor = label.getAttribute("for");

                if (!currentFor) return;

                label.setAttribute(
                    "for",
                    currentFor.replace(
                        /Items_\d+__/g,
                        `Items_${index}__`
                    )
                );

            });

        });

        nextIndex = items.length;

    }

    // ==============================
    // Update Sales Order Overview
    // ==============================

    function updateOverview() {

        const items = getItems();

        let selectedProducts = 0;
        let totalQuantity = 0;
        let subtotal = 0;
        let itemsDiscount = 0;

        items.forEach(function (item) {

            const productIdInput = item.querySelector(".item-product-id");
            const quantityInput = item.querySelector(".item-quantity");
            const discountInput = item.querySelector(".item-discount");

            const productId = getNumber(productIdInput?.value);
            const quantity = getNumber(quantityInput?.value);
            const sellingPrice = getNumber(item.dataset.productSellingPrice);
            const discount = Math.max(0, getNumber(discountInput?.value));

            if (productId > 0) {

                selectedProducts++;

                totalQuantity += quantity;

                subtotal += sellingPrice * quantity;

                itemsDiscount += discount;

            }

        });

        const orderDiscount = Math.max(
            0,
            getNumber(orderDiscountInput?.value)
        );

        const totalDiscount = itemsDiscount + orderDiscount;

        const totalAmount = Math.max(
            0,
            subtotal - totalDiscount
        );

        if (summaryItemCount) {
            summaryItemCount.textContent = selectedProducts;
        }

        if (itemCount) {
            itemCount.textContent = selectedProducts;
        }

        if (summaryQuantity) {
            summaryQuantity.textContent = formatQuantity(totalQuantity);
        }

        if (summarySubtotal) {
            summarySubtotal.textContent = formatNumber(subtotal);
        }

        if (summaryTotalDiscount) {
            summaryTotalDiscount.textContent = formatNumber(totalDiscount);
        }

        if (summaryTotalAmount) {
            summaryTotalAmount.textContent = formatNumber(totalAmount);
        }

    }

    // ==============================
    // Customer Search Helpers
    // ==============================

    function clearCustomerSelection() {

        customerId.value = "";

        if (selectedCustomerName) {
            selectedCustomerName.textContent = "";
        }

        selectedCustomerInfo.hidden = true;

        customerSearch.value = "";

        customerSearch.classList.remove("input-validation-error");

        const validationMessage = form.querySelector(
            '[data-valmsg-for="CustomerId"]'
        );

        if (validationMessage) {

            validationMessage.textContent = "";

            validationMessage.classList.remove("field-validation-error");
            validationMessage.classList.add("field-validation-valid");

        }

    }

    function selectCustomer(customer) {

        const id = getProperty(customer, "id", "Id");
        const name = getProperty(customer, "name", "Name");

        if (id === null || id === undefined || !name) {
            return;
        }

        customerId.value = id;

        customerSearch.value = "";

        if (selectedCustomerName) {
            selectedCustomerName.textContent = name;
        }

        selectedCustomerInfo.hidden = false;

        customerSearch.classList.remove("input-validation-error");

        const validationMessage = form.querySelector(
            '[data-valmsg-for="CustomerId"]'
        );

        if (validationMessage) {

            validationMessage.textContent = "";

            validationMessage.classList.remove("field-validation-error");
            validationMessage.classList.add("field-validation-valid");

        }

        hideResults(customerResults);

    }

    // ==============================
    // Render Customer Results
    // ==============================

    function renderCustomerResults(customers) {

        customerResults.replaceChildren();

        if (!customers.length) {

            showMessage(
                customerResults,
                "No matching customers found."
            );

            return;

        }

        customers.forEach(function (customer) {

            const id = getProperty(customer, "id", "Id");
            const name = getProperty(customer, "name", "Name");
            const email = getProperty(customer, "email", "Email");
            const phone = getProperty(customer, "phone", "Phone");

            if (
                id === null ||
                id === undefined ||
                !name
            ) {
                return;
            }

            const button = document.createElement("button");

            button.type = "button";
            button.className = "sales-search-result";

            const info = document.createElement("div");

            info.className = "sales-search-result-main";

            const nameElement = document.createElement("strong");

            nameElement.textContent = name;

            const detailsElement = document.createElement("small");

            const details = [];

            if (email) details.push(email);

            if (phone) details.push(phone);

            detailsElement.textContent = details.length
                ? details.join(" | ")
                : "No contact information";

            info.appendChild(nameElement);
            info.appendChild(detailsElement);

            const icon = document.createElement("i");

            icon.className = "bi bi-person-check";

            button.appendChild(info);
            button.appendChild(icon);

            button.addEventListener("click", function () {

                selectCustomer(customer);

            });

            customerResults.appendChild(button);

        });

        if (!customerResults.children.length) {

            showMessage(
                customerResults,
                "No matching customers found."
            );

            return;

        }

        customerResults.hidden = false;
        customerResults.classList.add("show");

    }

    // ==============================
    // Search Customers
    // ==============================

    async function searchCustomers(term) {

        if (customerSearchController) {
            customerSearchController.abort();
        }

        const controller = new AbortController();

        customerSearchController = controller;

        showMessage(
            customerResults,
            "Searching customers..."
        );

        try {

            const customers = await fetchSearchResults(
                customerSearchUrl,
                term,
                controller
            );

            if (
                customerSearch.value.trim() !== term ||
                customerId.value !== "" ||
                customerSearchController !== controller
            ) {
                return;
            }

            renderCustomerResults(customers);

        } catch (error) {

            if (error.name === "AbortError") {
                return;
            }

            console.error("Customer search error:", error);

            showMessage(
                customerResults,
                "Unable to search customers. Please try again."
            );

        }

    }

    // ==============================
    // Handle Customer Search
    // ==============================

    customerSearch.addEventListener("input", function () {

        const term = customerSearch.value.trim();

        if (customerId.value) {
            customerId.value = "";
            if (selectedCustomerName) {
                selectedCustomerName.textContent = "";
            }
            selectedCustomerInfo.hidden = true;
        }

        customerSearch.classList.remove("input-validation-error");

        clearTimeout(customerSearchTimer);

        if (customerSearchController) {
            customerSearchController.abort();
        }

        if (term.length < 2) {

            hideResults(customerResults);

            return;

        }

        customerSearchTimer = setTimeout(function () {

            searchCustomers(term);

        }, 300);

    });

    // ==============================
    // Clear Customer Selection
    // ==============================

    if (clearCustomerButton) {

        clearCustomerButton.addEventListener("click", function () {

            clearCustomerSelection();

            hideResults(customerResults);

            customerSearch.focus();

        });

    }

    // ==============================
    // Product Search Helpers
    // ==============================

    function getProductId(product) {

        return getProperty(product, "id", "Id");

    }

    function getProductName(product) {

        return getProperty(product, "name", "Name");

    }

    function getProductSku(product) {

        return getProperty(product, "sku", "SKU");

    }

    function getProductSellingPrice(product) {

        return getNumber(
            getProperty(product, "sellingPrice", "SellingPrice")
        );

    }

    function isProductAlreadySelected(productId, currentItem) {

        return Array.from(getItems()).some(function (item) {

            if (item === currentItem) {
                return false;
            }

            const selectedProduct = item.querySelector(".item-product-id");

            return selectedProduct &&
                String(selectedProduct.value) === String(productId);

        });

    }

    // ==============================
    // Render Product Results
    // ==============================

    function renderProductResults(item, products) {

        const resultsContainer = item.querySelector(
            ".product-search-results"
        );

        if (!resultsContainer) return;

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
            const sellingPrice = getProductSellingPrice(product);

            if (
                id === null ||
                id === undefined ||
                !name
            ) {
                return;
            }

            const button = document.createElement("button");

            button.type = "button";
            button.className = "sales-search-result";

            button.dataset.productId = id;
            button.dataset.productName = name;
            button.dataset.productSku = sku || "";
            button.dataset.productPrice = sellingPrice;

            const info = document.createElement("div");

            info.className = "sales-search-result-main";

            const nameElement = document.createElement("strong");

            nameElement.textContent = name;

            const detailsElement = document.createElement("small");

            detailsElement.textContent =
                `${sku || "No SKU"} | ${formatNumber(sellingPrice)} EGP`;

            info.appendChild(nameElement);
            info.appendChild(detailsElement);

            const icon = document.createElement("i");

            const alreadySelected = isProductAlreadySelected(id, item);

            if (alreadySelected) {

                icon.className = "bi bi-check-circle";

                button.disabled = true;
                button.classList.add("disabled");

                button.title = "This product is already selected.";

            } else {

                icon.className = "bi bi-plus-circle";

            }

            button.appendChild(info);
            button.appendChild(icon);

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
        resultsContainer.classList.add("show");

    }

    // ==============================
    // Search Products
    // ==============================

    async function searchProducts(item, term) {

        const searchInput = item.querySelector(
            ".item-product-search"
        );

        const resultsContainer = item.querySelector(
            ".product-search-results"
        );

        if (!searchInput || !resultsContainer) {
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

            if (
                !item.isConnected ||
                searchInput.value.trim() !== term ||
                productSearchControllers.get(searchInput) !== controller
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

    // ==============================
    // Product Selection
    // ==============================

    function selectProduct(resultButton) {

        const item = resultButton.closest(".order-item-row");

        if (!item) return;

        const searchInput = item.querySelector(
            ".item-product-search"
        );

        const productIdInput = item.querySelector(
            ".item-product-id"
        );

        const selectedInfo = item.querySelector(
            ".product-selected-info"
        );

        const validationMessage = item.querySelector(
            ".product-validation-message"
        );

        const resultsContainer = item.querySelector(
            ".product-search-results"
        );

        if (
            !searchInput ||
            !productIdInput ||
            !selectedInfo
        ) {
            return;
        }

        const productId = resultButton.dataset.productId;
        const productName = resultButton.dataset.productName;
        const productSku = resultButton.dataset.productSku;

        const productPrice = getNumber(
            resultButton.dataset.productPrice
        );

        if (!productId || !productName) {
            return;
        }

        if (isProductAlreadySelected(productId, item)) {

            showMessage(
                resultsContainer,
                "This product has already been selected."
            );

            return;

        }

        productIdInput.value = productId;

        item.dataset.productSellingPrice = productPrice;

        searchInput.value = productName;

        selectedInfo.textContent =
            `${productSku || "No SKU"} | ${formatNumber(productPrice)} EGP`;

        selectedInfo.classList.add("show");

        searchInput.classList.remove("input-validation-error");

        if (validationMessage) {
            validationMessage.textContent = "";
        }

        hideResults(resultsContainer);

        updateOverview();

    }

    // ==============================
    // Handle Product Search
    // ==============================

    function handleProductSearch(searchInput) {

        const item = searchInput.closest(".order-item-row");

        if (!item) return;

        const productIdInput = item.querySelector(".item-product-id");
        const selectedInfo = item.querySelector(".product-selected-info");

        const resultsContainer = item.querySelector(
            ".product-search-results"
        );

        const validationMessage = item.querySelector(
            ".product-validation-message"
        );

        if (!productIdInput || !resultsContainer) {
            return;
        }

        productIdInput.value = "0";

        delete item.dataset.productSellingPrice;

        if (selectedInfo) {

            selectedInfo.textContent = "";

            selectedInfo.classList.remove("show");

        }

        if (validationMessage) {
            validationMessage.textContent = "";
        }

        searchInput.classList.remove("input-validation-error");

        const previousTimer = productSearchTimers.get(searchInput);

        if (previousTimer) {
            clearTimeout(previousTimer);
        }

        const previousController = productSearchControllers.get(searchInput);

        if (previousController) {
            previousController.abort();
        }

        updateOverview();

        const term = searchInput.value.trim();

        if (term.length < 2) {

            hideResults(resultsContainer);

            return;

        }

        const timer = setTimeout(function () {

            searchProducts(item, term);

        }, 300);

        productSearchTimers.set(searchInput, timer);

    }

    // ==============================
    // Validation Setup
    // ==============================

    function rebuildValidation() {

        if (
            !window.jQuery ||
            !jQuery.validator ||
            !jQuery.validator.unobtrusive
        ) {
            return;
        }

        const formElement = jQuery(form);

        formElement.removeData("validator");

        formElement.removeData("unobtrusiveValidation");

        jQuery.validator.unobtrusive.parse(form);

    }

    // ==============================
    // Add New Sales Order Item
    // ==============================

    function addSalesOrderItem() {

        const newItemHTML = itemTemplate.innerHTML.replace(
            /__index__/g,
            nextIndex
        );

        itemsContainer.insertAdjacentHTML(
            "beforeend",
            newItemHTML
        );

        nextIndex++;

        reindexItems();

        updateOverview();

        rebuildValidation();

        const items = getItems();

        const lastItem = items[items.length - 1];

        if (lastItem) {

            lastItem.querySelector(
                ".item-product-search"
            )?.focus();

        }

    }

    // ==============================
    // Remove Sales Order Item
    // ==============================

    function removeSalesOrderItem(button) {

        const item = button.closest(".order-item-row");

        if (!item) return;

        const items = getItems();

        const searchInput = item.querySelector(
            ".item-product-search"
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

        if (items.length === 1) {

            const productSearchInput = item.querySelector(
                ".item-product-search"
            );

            const productIdInput = item.querySelector(
                ".item-product-id"
            );

            const quantityInput = item.querySelector(
                ".item-quantity"
            );

            const discountInput = item.querySelector(
                ".item-discount"
            );

            const selectedInfo = item.querySelector(
                ".product-selected-info"
            );

            const validationMessage = item.querySelector(
                ".product-validation-message"
            );

            if (productSearchInput) {

                productSearchInput.value = "";

                productSearchInput.classList.remove(
                    "input-validation-error"
                );

            }

            if (productIdInput) {
                productIdInput.value = "0";
            }

            if (quantityInput) {
                quantityInput.value = "1";
            }

            if (discountInput) {
                discountInput.value = "0";
            }

            delete item.dataset.productSellingPrice;

            if (selectedInfo) {

                selectedInfo.textContent = "";

                selectedInfo.classList.remove("show");

            }

            if (validationMessage) {
                validationMessage.textContent = "";
            }

            hideResults(
                item.querySelector(".product-search-results")
            );

        } else {

            item.remove();

        }

        reindexItems();

        updateOverview();

    }

    // ==============================
    // Validation
    // ==============================

    function showProductValidation(item, message) {

        const searchInput = item.querySelector(
            ".item-product-search"
        );

        const validationMessage = item.querySelector(
            ".product-validation-message"
        );

        if (searchInput) {
            searchInput.classList.add("input-validation-error");
        }

        if (validationMessage) {
            validationMessage.textContent = message;
        }

    }

    function validateCustomer() {

        if (!customerId.value || getNumber(customerId.value) <= 0) {

            customerSearch.classList.add("input-validation-error");

            const validationMessage = form.querySelector(
                '[data-valmsg-for="CustomerId"]'
            );

            if (validationMessage) {
                validationMessage.textContent = "Please select a customer.";
            }

            return false;

        }

        customerSearch.classList.remove("input-validation-error");

        return true;

    }

    function validateItems() {

        const items = getItems();

        let isValid = true;

        const selectedProductIds = new Set();

        if (items.length === 0) {
            return false;
        }

        items.forEach(function (item) {

            const productIdInput = item.querySelector(".item-product-id");
            const quantityInput = item.querySelector(".item-quantity");
            const discountInput = item.querySelector(".item-discount");

            if (
                !productIdInput ||
                !quantityInput ||
                !discountInput
            ) {

                isValid = false;

                return;

            }

            const productId = getNumber(productIdInput.value);
            const quantity = getNumber(quantityInput.value);
            const discount = getNumber(discountInput.value);

            // Product validation.
            if (productId <= 0) {

                showProductValidation(
                    item,
                    "Please select a product."
                );

                isValid = false;

            } else if (selectedProductIds.has(productId)) {

                showProductValidation(
                    item,
                    "This product is already selected."
                );

                isValid = false;

            } else {

                selectedProductIds.add(productId);

                const searchInput = item.querySelector(
                    ".item-product-search"
                );

                const validationMessage = item.querySelector(
                    ".product-validation-message"
                );

                if (searchInput) {
                    searchInput.classList.remove("input-validation-error");
                }

                if (validationMessage) {
                    validationMessage.textContent = "";
                }

            }

            // Quantity validation.
            if (quantity <= 0) {

                quantityInput.classList.add("input-validation-error");

                isValid = false;

            } else {

                quantityInput.classList.remove("input-validation-error");

            }

            // Discount validation.
            if (discount < 0) {

                discountInput.classList.add("input-validation-error");

                isValid = false;

            } else {

                discountInput.classList.remove("input-validation-error");

            }

        });

        return isValid;

    }

    // ==============================
    // Event: Add Item
    // ==============================

    addItemButton.addEventListener("click", function () {

        addSalesOrderItem();

    });

    // ==============================
    // Event: Select Product / Remove Item
    // ==============================

    itemsContainer.addEventListener("click", function (event) {

        const target = event.target;

        if (!(target instanceof Element)) {
            return;
        }

        const resultButton = target.closest(
            ".product-search-results .sales-search-result"
        );

        if (resultButton && !resultButton.disabled) {

            selectProduct(resultButton);

            return;

        }

        const removeButton = target.closest(
            ".sales-remove-item"
        );

        if (removeButton) {

            removeSalesOrderItem(removeButton);

        }

    });

    // ==============================
    // Event: Product Search / Quantity / Discount
    // ==============================

    itemsContainer.addEventListener("input", function (event) {

        const target = event.target;

        if (!(target instanceof Element)) {
            return;
        }

        if (target.matches(".item-product-search")) {

            handleProductSearch(target);

            return;

        }

        if (
            target.matches(".item-quantity") ||
            target.matches(".item-discount")
        ) {

            updateOverview();

        }

    });

    // ==============================
    // Event: Order Discount
    // ==============================

    if (orderDiscountInput) {

        orderDiscountInput.addEventListener("input", function () {

            updateOverview();

        });

    }

    // ==============================
    // Event: Close Search Results
    // ==============================

    document.addEventListener("click", function (event) {

        const target = event.target;

        if (!(target instanceof Element)) {
            return;
        }

        if (!target.closest(".sales-search-wrapper")) {

            getItems().forEach(function (item) {

                hideResults(
                    item.querySelector(".product-search-results")
                );

            });

            hideResults(customerResults);

        }

    });

    // ==============================
    // Event: Form Submission
    // ==============================

    form.addEventListener("submit", function (event) {

        reindexItems();

        let isValid = true;

        if (!validateCustomer()) {
            isValid = false;
        }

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

                firstInvalidInput.focus();

            }

            return;

        }

        if (saveOrderButton) {

            saveOrderButton.disabled = true;

            saveOrderButton.innerHTML =
                '<i class="bi bi-hourglass-split"></i> Creating Order...';

        }

    });

    // ==============================
    // Initial Setup
    // ==============================

    if (getItems().length === 0) {

        addSalesOrderItem();

    } else {

        reindexItems();

    }

    updateOverview();

});
