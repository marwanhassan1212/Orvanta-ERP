
document.addEventListener("DOMContentLoaded", function () {

    // ==========================================
    // DOM Elements
    // ==========================================

    const form = document.getElementById("salesOrderForm");

    const itemsBody = document.getElementById("orderItemsBody");
    const productSearch = document.getElementById("productSearch");
    const searchResults = document.getElementById("productSearchResults");

    const itemCount = document.getElementById("itemCount");
    const summaryItemCount = document.getElementById("summaryItemCount");
    const summaryQuantity = document.getElementById("summaryQuantity");
    const summarySubtotal = document.getElementById("summarySubtotal");
    const summaryDiscount = document.getElementById("summaryDiscount");
    const summaryGrandTotal = document.getElementById("summaryGrandTotal");

    const orderDiscountInput = document.getElementById("orderDiscount");
    const emptyItemsMessage = document.getElementById("emptyItemsMessage");

    // ==========================================
    // Variables
    // ==========================================

    let searchTimeout = null;
    let searchController = null;

    // ==========================================
    // Helper Functions
    // ==========================================

    function formatCurrency(value) {
        return Number(value).toLocaleString("en-US", {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        }) + " EGP";
    }

    function formatQuantity(value) {
        return Number(value).toLocaleString("en-US", {
            minimumFractionDigits: 3,
            maximumFractionDigits: 3
        });
    }

    function getNumber(value) {
        const number = parseFloat(value);
        return Number.isFinite(number) ? number : 0;
    }

    function escapeHtml(value) {
        return String(value ?? "").replace(/[&<>"']/g, function (character) {
            return {
                "&": "&amp;",
                "<": "&lt;",
                ">": "&gt;",
                '"': "&quot;",
                "'": "&#39;"
            }[character];
        });
    }

    function getRows() {
        return Array.from(itemsBody.querySelectorAll(".order-item-row"));
    }

    function getProductIds() {
        return getRows().map(row =>
            Number(row.querySelector(".product-id").value)
        );
    }

    // ==========================================
    // Reindex Items
    // ==========================================

    function reindexItems() {

        const rows = getRows();

        rows.forEach((row, index) => {

            row.querySelector(".item-id").name =
                `Items[${index}].Id`;

            row.querySelector(".product-id").name =
                `Items[${index}].ProductId`;

            row.querySelector(".item-quantity").name =
                `Items[${index}].Quantity`;

            row.querySelector(".item-discount").name =
                `Items[${index}].Discount`;

        });

    }

    // ==========================================
    // Calculate Order Summary
    // ==========================================

    function calculateSummary() {

        const rows = getRows();

        let totalQuantity = 0;
        let subtotal = 0;
        let totalItemDiscount = 0;

        rows.forEach(row => {

            const priceElement = row.querySelector(".item-price");

            const quantityInput = row.querySelector(".item-quantity");
            const discountInput = row.querySelector(".item-discount");

            const price = getNumber(priceElement.dataset.price);
            const quantity = getNumber(quantityInput.value);
            const discount = getNumber(discountInput.value);

            const lineSubtotal = price * quantity;

            const lineTotal = Math.max(0, lineSubtotal - discount);

            totalQuantity += quantity;
            subtotal += lineSubtotal;
            totalItemDiscount += discount;

            row.querySelector(".item-total").textContent =
                formatCurrency(lineTotal);

        });

        const orderDiscount = getNumber(orderDiscountInput.value);

        const totalDiscount = totalItemDiscount + orderDiscount;

        const grandTotal = Math.max(0, subtotal - totalDiscount);

        // Summary

        summaryItemCount.textContent = rows.length;

        summaryQuantity.textContent =
            formatQuantity(totalQuantity);

        summarySubtotal.textContent =
            formatCurrency(subtotal);

        summaryDiscount.textContent =
            formatCurrency(totalDiscount);

        summaryGrandTotal.textContent =
            formatCurrency(grandTotal);

        itemCount.textContent =
            `${rows.length} Items`;

        // Empty State

        emptyItemsMessage.style.display =
            rows.length === 0 ? "block" : "none";

        document.getElementById("orderItemsTable").style.display =
            rows.length === 0 ? "none" : "table";

    }

    // ==========================================
    // Update Existing Rows
    // ==========================================

    function updateAllRows() {

        getRows().forEach(row => {

            const quantityInput = row.querySelector(".item-quantity");
            const discountInput = row.querySelector(".item-discount");

            if (getNumber(quantityInput.value) < 0) {
                quantityInput.value = 0;
            }

            if (getNumber(discountInput.value) < 0) {
                discountInput.value = 0;
            }

        });

        calculateSummary();

    }

    // ==========================================
    // Create Product Row
    // ==========================================

    function createProductRow(product) {

        const row = document.createElement("tr");

        row.className = "order-item-row";

        row.dataset.productId = product.id;

        row.innerHTML = `

            <td>

                <input type="hidden"
                       class="item-id"
                       value="0" />

                <input type="hidden"
                       class="product-id"
                       value="${product.id}" />

                <div class="product-name">
                    ${escapeHtml(product.name)}
                </div>

                <div class="product-sku">
                    ${escapeHtml(product.sku)}
                </div>

            </td>

            <td>

                <span class="item-price"
                      data-price="${product.sellingPrice}">
                    ${formatCurrency(product.sellingPrice)}
                </span>

            </td>

            <td>

                <input type="number"
                       class="form-control item-quantity"
                       value="1"
                       min="0.001"
                       step="0.001"
                       required />

            </td>

            <td>

                <input type="number"
                       class="form-control item-discount"
                       value="0"
                       min="0"
                       step="0.01"
                       required />

            </td>

            <td>

                <span class="item-total">
                    ${formatCurrency(product.sellingPrice)}
                </span>

            </td>

            <td class="text-center">

                <button type="button"
                        class="btn btn-outline-danger remove-item">

                    <i class="bi bi-trash"></i>

                </button>

            </td>

        `;

        return row;

    }

    // ==========================================
    // Add Product
    // ==========================================

    function addProduct(product) {

        const productId = Number(product.id);

        if (!productId || !Number.isFinite(productId)) {
            return;
        }

        const existingIds = getProductIds();

        // Prevent Duplicate Products

        if (existingIds.includes(productId)) {

            const existingRow = getRows().find(row =>
                Number(row.dataset.productId) === productId
            );

            if (existingRow) {

                const quantityInput =
                    existingRow.querySelector(".item-quantity");

                quantityInput.focus();

                quantityInput.select();

            }

            return;
        }

        const row = createProductRow({
            id: productId,
            name: product.name,
            sku: product.sku,
            sellingPrice: getNumber(product.sellingPrice)
        });

        itemsBody.appendChild(row);

        reindexItems();

        calculateSummary();

    }

    // ==========================================
    // Remove Product
    // ==========================================

    itemsBody.addEventListener("click", function (event) {

        const removeButton = event.target.closest(".remove-item");

        if (!removeButton) {
            return;
        }

        const row = removeButton.closest(".order-item-row");

        if (!row) {
            return;
        }

        row.remove();

        reindexItems();

        calculateSummary();

    });

    // ==========================================
    // Quantity & Discount Changes
    // ==========================================

    itemsBody.addEventListener("input", function (event) {

        if (
            event.target.classList.contains("item-quantity") ||
            event.target.classList.contains("item-discount")
        ) {
            calculateSummary();
        }

    });

    // ==========================================
    // Order Discount Changes
    // ==========================================

    orderDiscountInput.addEventListener("input", function () {

        calculateSummary();

    });

    // ==========================================
    // Product Search
    // ==========================================

    function hideSearchResults() {

        searchResults.style.display = "none";
        searchResults.innerHTML = "";

    }

    function showSearchMessage(message) {

        searchResults.innerHTML = `
            <div class="search-empty">
                ${escapeHtml(message)}
            </div>
        `;

        searchResults.style.display = "block";

    }

    function renderSearchResults(products) {

        searchResults.innerHTML = "";

        if (!products.length) {

            showSearchMessage("No products found.");

            return;
        }

        const existingIds = getProductIds();

        products.forEach(product => {

            const alreadyAdded =
                existingIds.includes(Number(product.id));

            const result = document.createElement("div");

            result.className = "search-result-item";

            result.innerHTML = `

                <div>

                    <div class="search-result-name">
                        ${escapeHtml(product.name)}
                    </div>

                    <div class="search-result-sku">
                        ${escapeHtml(product.sku)}
                    </div>

                </div>

                <div class="text-end">

                    <div class="search-result-price">
                        ${formatCurrency(product.sellingPrice)}
                    </div>

                    <small class="text-muted">
                        ${alreadyAdded ? "Already Added" : "Click to Add"}
                    </small>

                </div>

            `;

            if (!alreadyAdded) {

                result.addEventListener("click", function () {

                    addProduct(product);

                    productSearch.value = "";

                    hideSearchResults();

                });

            } else {

                result.style.opacity = "0.55";
                result.style.cursor = "not-allowed";

            }

            searchResults.appendChild(result);

        });

        searchResults.style.display = "block";

    }

    async function searchProducts(term) {

        if (searchController) {
            searchController.abort();
        }

        searchController = new AbortController();

        try {

            const response = await fetch(
                `/SalesOrder/SearchProducts?term=${encodeURIComponent(term)}`,
                {
                    method: "GET",
                    headers: {
                        "Accept": "application/json"
                    },
                    signal: searchController.signal
                }
            );

            if (!response.ok) {
                throw new Error("Failed to search products.");
            }

            const products = await response.json();

            if (productSearch.value.trim() !== term) {
                return;
            }

            renderSearchResults(products);

        } catch (error) {

            if (error.name === "AbortError") {
                return;
            }

            showSearchMessage("Something went wrong. Please try again.");

            console.error("Product Search Error:", error);

        }

    }

    // ==========================================
    // Search Input
    // ==========================================

    productSearch.addEventListener("input", function () {

        const term = productSearch.value.trim();

        clearTimeout(searchTimeout);

        if (searchController) {
            searchController.abort();
        }

        if (term.length < 2) {

            hideSearchResults();

            return;
        }

        searchTimeout = setTimeout(function () {

            searchProducts(term);

        }, 300);

    });

    // ==========================================
    // Hide Search Results
    // ==========================================

    document.addEventListener("click", function (event) {

        if (
            !productSearch.contains(event.target) &&
            !searchResults.contains(event.target)
        ) {
            hideSearchResults();
        }

    });

    productSearch.addEventListener("keydown", function (event) {

        if (event.key === "Escape") {

            hideSearchResults();

            productSearch.blur();

        }

    });

    // ==========================================
    // Form Validation
    // ==========================================

    form.addEventListener("submit", function (event) {

        reindexItems();

        const rows = getRows();

        let isValid = true;

        if (rows.length === 0) {

            event.preventDefault();

            alert("Please add at least one product.");

            return;
        }

        rows.forEach(row => {

            const quantityInput =
                row.querySelector(".item-quantity");

            const discountInput =
                row.querySelector(".item-discount");

            const price = getNumber(
                row.querySelector(".item-price").dataset.price
            );

            const quantity = getNumber(quantityInput.value);

            const discount = getNumber(discountInput.value);

            const lineSubtotal = price * quantity;

            if (
                quantity <= 0 ||
                discount < 0 ||
                discount > lineSubtotal
            ) {

                isValid = false;

                if (quantity <= 0) {
                    quantityInput.classList.add("is-invalid");
                }

                if (
                    discount < 0 ||
                    discount > lineSubtotal
                ) {
                    discountInput.classList.add("is-invalid");
                }

            } else {

                quantityInput.classList.remove("is-invalid");
                discountInput.classList.remove("is-invalid");

            }

        });

        const orderDiscount = getNumber(orderDiscountInput.value);

        if (orderDiscount < 0) {

            isValid = false;

            orderDiscountInput.classList.add("is-invalid");

        } else {

            orderDiscountInput.classList.remove("is-invalid");

        }

        if (!isValid) {

            event.preventDefault();

            alert("Please check product quantities and discounts.");

        }

    });

    // ==========================================
    // Initial Load
    // ==========================================

    reindexItems();

    calculateSummary();

});
