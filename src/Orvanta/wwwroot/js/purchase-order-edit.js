
document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("purchaseOrderForm");

    if (!form) return;

    const itemsContainer = document.getElementById("purchaseItemsContainer");
    const template = document.getElementById("purchaseItemTemplate");
    const addButton = document.getElementById("addPurchaseItem");
    const noItemsMessage = document.getElementById("noPurchaseItems");

    const supplierSearch = document.getElementById("supplierSearch");
    const supplierIdInput = document.getElementById("SupplierId");
    const supplierResults = document.getElementById("supplierSearchResults");

    const productsUrl = form.dataset.productsUrl;
    const suppliersUrl = form.dataset.suppliersUrl;

    const subtotalElement = document.getElementById("purchaseSubtotal");
    const totalDiscountElement = document.getElementById("purchaseTotalDiscount");
    const totalAmountElement = document.getElementById("purchaseTotalAmount");

    let productSearchController = null;
    let supplierSearchController = null;

    let productSearchTimeout = null;
    let supplierSearchTimeout = null;

    // -----------------------------------------
    // Helpers
    // -----------------------------------------

    function formatCurrency(value) {
        return `EGP ${Number(value || 0).toFixed(2)}`;
    }

    function getProperty(object, camelCase, pascalCase) {
        return object[camelCase] ?? object[pascalCase];
    }

    async function fetchResults(url, term, controller) {
        const response = await fetch(
            `${url}?term=${encodeURIComponent(term)}`,
            {
                method: "GET",
                headers: {
                    "Accept": "application/json"
                },
                signal: controller.signal
            }
        );

        if (!response.ok) {
            throw new Error("Unable to retrieve search results.");
        }

        return await response.json();
    }

    function closeResults(resultsElement) {
        resultsElement.innerHTML = "";
        resultsElement.style.display = "none";
    }

    function showEmptyResult(resultsElement, message) {
        resultsElement.innerHTML = "";

        const messageElement = document.createElement("div");
        messageElement.className = "purchase-search-empty";
        messageElement.textContent = message;

        resultsElement.appendChild(messageElement);
        resultsElement.style.display = "block";
    }

    // -----------------------------------------
    // Supplier Search
    // -----------------------------------------

    supplierSearch.addEventListener("input", () => {
        const term = supplierSearch.value.trim();

        // Any manual edit means the previous supplier is no longer selected.
        supplierIdInput.value = "";

        clearTimeout(supplierSearchTimeout);

        if (supplierSearchController) {
            supplierSearchController.abort();
        }

        if (term.length < 2) {
            closeResults(supplierResults);
            return;
        }

        supplierSearchTimeout = setTimeout(async () => {
            supplierSearchController = new AbortController();

            try {
                const suppliers = await fetchResults(
                    suppliersUrl,
                    term,
                    supplierSearchController
                );

                supplierResults.innerHTML = "";

                if (!Array.isArray(suppliers) || suppliers.length === 0) {
                    showEmptyResult(supplierResults, "No suppliers found.");
                    return;
                }

                suppliers.forEach(supplier => {
                    const id = getProperty(supplier, "id", "Id");
                    const name = getProperty(supplier, "name", "Name");
                    const email = getProperty(supplier, "email", "Email");
                    const phone = getProperty(supplier, "phone", "Phone");

                    const result = document.createElement("button");
                    result.type = "button";
                    result.className = "purchase-search-result";

                    const title = document.createElement("strong");
                    title.textContent = name;

                    const details = document.createElement("small");
                    details.textContent = [email, phone]
                        .filter(Boolean)
                        .join(" | ");

                    result.appendChild(title);
                    result.appendChild(details);

                    result.addEventListener("click", () => {
                        supplierIdInput.value = id;
                        supplierSearch.value = name;
                        closeResults(supplierResults);
                    });

                    supplierResults.appendChild(result);
                });

                supplierResults.style.display = "block";

            } catch (error) {
                if (error.name !== "AbortError") {
                    console.error("Supplier search error:", error);
                    showEmptyResult(supplierResults, "Unable to search suppliers.");
                }
            }
        }, 300);
    });

    // -----------------------------------------
    // Product Search
    // -----------------------------------------

    function setupProductSearch(searchInput) {
        const item = searchInput.closest(".purchase-item");

        const productIdInput = item.querySelector(".product-id");
        const resultsContainer = item.querySelector(".product-search-results");
        const unitPriceInput = item.querySelector(".item-unit-price");

        let searchTimeout = null;
        let searchController = null;

        searchInput.addEventListener("input", () => {
            const term = searchInput.value.trim();

            // Clear previous selection when the user edits the product name.
            productIdInput.value = "";

            clearTimeout(searchTimeout);

            if (searchController) {
                searchController.abort();
            }

            if (term.length < 2) {
                closeResults(resultsContainer);
                return;
            }

            searchTimeout = setTimeout(async () => {
                searchController = new AbortController();

                try {
                    const products = await fetchResults(
                        productsUrl,
                        term,
                        searchController
                    );

                    resultsContainer.innerHTML = "";

                    if (!Array.isArray(products) || products.length === 0) {
                        showEmptyResult(resultsContainer, "No products found.");
                        return;
                    }

                    products.forEach(product => {
                        const id = getProperty(product, "id", "Id");
                        const name = getProperty(product, "name", "Name");
                        const sku = getProperty(product, "sku", "SKU");
                        const costPrice = getProperty(
                            product,
                            "costPrice",
                            "CostPrice"
                        );

                        const result = document.createElement("button");
                        result.type = "button";
                        result.className = "purchase-search-result";

                        const title = document.createElement("strong");
                        title.textContent = name;

                        const details = document.createElement("small");
                        details.textContent =
                            `SKU: ${sku} | Cost Price: ${formatCurrency(costPrice)}`;

                        result.appendChild(title);
                        result.appendChild(details);

                        result.addEventListener("click", () => {
                            // Prevent adding the same product more than once.
                            const duplicate = [...itemsContainer.querySelectorAll(".purchase-item")]
                                .some(otherItem => {
                                    if (otherItem === item) return false;

                                    return otherItem.querySelector(".product-id").value === String(id);
                                });

                            if (duplicate) {
                                showEmptyResult(
                                    resultsContainer,
                                    "This product has already been added."
                                );
                                return;
                            }

                            productIdInput.value = id;
                            searchInput.value = name;

                            // Automatically fill Unit Price from Product CostPrice.
                            unitPriceInput.value = Number(costPrice).toFixed(2);

                            closeResults(resultsContainer);
                            calculateTotals();
                        });

                        resultsContainer.appendChild(result);
                    });

                    resultsContainer.style.display = "block";

                } catch (error) {
                    if (error.name !== "AbortError") {
                        console.error("Product search error:", error);
                        showEmptyResult(resultsContainer, "Unable to search products.");
                    }
                }
            }, 300);
        });
    }

    // -----------------------------------------
    // Reindex Items
    // -----------------------------------------

    function reindexItems() {
        const items = itemsContainer.querySelectorAll(".purchase-item");

        items.forEach((item, index) => {
            item.dataset.index = index;

            const itemNumber = item.querySelector(".item-number");

            if (itemNumber) {
                itemNumber.textContent = index + 1;
            }

            item.querySelectorAll("[name]").forEach(element => {
                element.name = element.name.replace(
                    /Items\[\d+\]/g,
                    `Items[${index}]`
                );
            });

            item.querySelectorAll("[id]").forEach(element => {
                element.id = element.id.replace(
                    /Items_\d+__/g,
                    `Items_${index}__`
                );
            });

            item.querySelectorAll("[data-valmsg-for]").forEach(element => {
                element.dataset.valmsgFor = element.dataset.valmsgFor.replace(
                    /Items\[\d+\]/g,
                    `Items[${index}]`
                );
            });
        });

        noItemsMessage.style.display = items.length === 0 ? "block" : "none";

        calculateTotals();
    }

    // -----------------------------------------
    // Add New Item
    // -----------------------------------------

    addButton.addEventListener("click", () => {
        const index = itemsContainer.querySelectorAll(".purchase-item").length;

        const html = template.innerHTML.replaceAll("__index__", index);

        itemsContainer.insertAdjacentHTML("beforeend", html);

        const newItem = itemsContainer.lastElementChild;
        const searchInput = newItem.querySelector(".product-search");

        setupProductSearch(searchInput);

        reindexItems();
    });

    // -----------------------------------------
    // Remove Item
    // -----------------------------------------

    itemsContainer.addEventListener("click", event => {
        const removeButton = event.target.closest(".remove-purchase-item");

        if (!removeButton) return;

        const item = removeButton.closest(".purchase-item");

        if (item) {
            item.remove();
            reindexItems();
        }
    });

    // -----------------------------------------
    // Calculate Totals
    // -----------------------------------------

    function calculateTotals() {
        let subtotal = 0;
        let totalDiscount = 0;

        const items = itemsContainer.querySelectorAll(".purchase-item");

        items.forEach(item => {
            const quantity = Number(
                item.querySelector(".item-quantity").value
            ) || 0;

            const unitPrice = Number(
                item.querySelector(".item-unit-price").value
            ) || 0;

            const discountInput = item.querySelector(".item-discount");

            let discount = Number(discountInput.value) || 0;

            const lineSubtotal = quantity * unitPrice;

            // Discount cannot exceed the line subtotal.
            if (discount > lineSubtotal) {
                discount = lineSubtotal;
                discountInput.value = discount.toFixed(2);
            }

            if (discount < 0) {
                discount = 0;
                discountInput.value = "0";
            }

            const lineTotal = lineSubtotal - discount;

            subtotal += lineSubtotal;
            totalDiscount += discount;

            const lineTotalElement = item.querySelector(".item-line-total");

            lineTotalElement.textContent = formatCurrency(lineTotal);
        });

        const totalAmount = subtotal - totalDiscount;

        subtotalElement.textContent = formatCurrency(subtotal);
        totalDiscountElement.textContent = formatCurrency(totalDiscount);
        totalAmountElement.textContent = formatCurrency(totalAmount);
    }

    // -----------------------------------------
    // Update Totals On Input
    // -----------------------------------------

    itemsContainer.addEventListener("input", event => {
        if (
            event.target.matches(".item-quantity") ||
            event.target.matches(".item-unit-price") ||
            event.target.matches(".item-discount")
        ) {
            calculateTotals();
        }
    });

    // -----------------------------------------
    // Initialize Existing Items
    // -----------------------------------------

    itemsContainer.querySelectorAll(".product-search").forEach(input => {
        setupProductSearch(input);
    });

    reindexItems();

    // -----------------------------------------
    // Close Search Results When Clicking Outside
    // -----------------------------------------

    document.addEventListener("click", event => {
        if (!event.target.closest(".purchase-search-wrapper")) {
            closeResults(supplierResults);

            itemsContainer.querySelectorAll(".product-search-results")
                .forEach(closeResults);
        }
    });

    // -----------------------------------------
    // Form Validation
    // -----------------------------------------

    form.addEventListener("submit", event => {
        let isValid = true;

        // Supplier must be selected from search results.
        if (!supplierIdInput.value) {
            isValid = false;
            supplierSearch.classList.add("is-invalid");
        } else {
            supplierSearch.classList.remove("is-invalid");
        }

        const items = itemsContainer.querySelectorAll(".purchase-item");

        if (items.length === 0) {
            isValid = false;
            alert("Please add at least one product.");
        }

        items.forEach(item => {
            const productId = item.querySelector(".product-id").value;
            const quantity = Number(item.querySelector(".item-quantity").value);
            const unitPrice = Number(item.querySelector(".item-unit-price").value);
            const discount = Number(item.querySelector(".item-discount").value) || 0;

            const lineSubtotal = quantity * unitPrice;

            if (
                !productId ||
                quantity <= 0 ||
                unitPrice <= 0 ||
                discount < 0 ||
                discount > lineSubtotal
            ) {
                isValid = false;
                item.classList.add("purchase-item-invalid");
            } else {
                item.classList.remove("purchase-item-invalid");
            }
        });

        if (!isValid) {
            event.preventDefault();

            const firstInvalid = form.querySelector(
                ".is-invalid, .purchase-item-invalid"
            );

            if (firstInvalid) {
                firstInvalid.scrollIntoView({
                    behavior: "smooth",
                    block: "center"
                });
            }
        }
    });
});
