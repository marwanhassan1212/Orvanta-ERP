
// ==========================================
// 1. Get HTML Elements
// ==========================================

/** @type {HTMLTableSectionElement | null} */
const itemsContainer = document.getElementById("itemsContainer");

/** @type {HTMLButtonElement | null} */
const addItemBtn = document.getElementById("addItemBtn");

/** @type {HTMLElement | null} */
const itemsCount = document.getElementById("itemsCount");

/** @type {HTMLSelectElement | null} */
const productOptionsTemplate = document.getElementById("productOptionsTemplate");

/** @type {HTMLFormElement | null} */
const adjustmentForm = document.getElementById("adjustmentForm");

/** @type {HTMLElement | null} */
const searchResults = document.getElementById("productSearchResults");

/** @type {HTMLElement | null} */
const searchResultsList = document.getElementById("productSearchResultsList");

/** @type {HTMLElement | null} */
const searchStatus = document.getElementById("productSearchStatus");

if (
    !itemsContainer ||
    !addItemBtn ||
    !itemsCount ||
    !productOptionsTemplate ||
    !adjustmentForm ||
    !searchResults ||
    !searchResultsList ||
    !searchStatus
) {
    console.error("Stock Adjustment: Required HTML elements were not found.");

} else {

    // ==========================================
    // 2. Active Search Input
    // ==========================================

    /** @type {HTMLInputElement | null} */
    let activeSearchInput = null;


    // ==========================================
    // 3. Update Products Count
    // ==========================================

    function updateItemsCount() {

        const count = itemsContainer.querySelectorAll(
            ".adjustment-item-row"
        ).length;

        itemsCount.textContent = `${count} products added`;
    }


    // ==========================================
    // 4. Update Item Indexes
    // ==========================================

    function updateItemIndexes() {

        /** @type {NodeListOf<HTMLTableRowElement>} */
        const rows = itemsContainer.querySelectorAll(
            ".adjustment-item-row"
        );

        rows.forEach((row, index) => {

            /** @type {HTMLSelectElement | null} */
            const select = row.querySelector(".product-select");

            /** @type {HTMLInputElement | null} */
            const quantity = row.querySelector(".adjustment-quantity");

            /** @type {HTMLInputElement | null} */
            const notes = row.querySelector(".adjustment-notes");

            if (select) {
                select.name = `Items[${index}].ProductId`;
                select.id = `Items_${index}__ProductId`;
            }

            if (quantity) {
                quantity.name = `Items[${index}].ActualQuantity`;
                quantity.id = `Items_${index}__ActualQuantity`;
            }

            if (notes) {
                notes.name = `Items[${index}].Notes`;
                notes.id = `Items_${index}__Notes`;
            }

        });

        updateItemsCount();
    }


    // ==========================================
    // 5. Get Already Selected Products
    // ==========================================

    /**
     * @param {HTMLSelectElement} currentSelect
     * @returns {string[]}
     */
    function getSelectedProducts(currentSelect) {

        /** @type {NodeListOf<HTMLSelectElement>} */
        const selects = itemsContainer.querySelectorAll(".product-select");

        return Array.from(selects)
            .filter(select =>
                select !== currentSelect && select.value !== ""
            )
            .map(select => select.value);
    }


    // ==========================================
    // 6. Hide Search Results
    // ==========================================

    function hideSearchResults() {

        searchResultsList.replaceChildren();

        const empty = document.createElement("div");

        empty.className = "product-search-empty";

        const icon = document.createElement("i");
        icon.className = "bi bi-search";

        const message = document.createElement("span");
        message.textContent = "Product search results will appear here.";

        empty.append(icon, message);

        searchResultsList.appendChild(empty);

        searchStatus.textContent =
            "Search for a product to display available results here.";

        activeSearchInput = null;
    }


    // ==========================================
    // 7. Display External Search Results
    // ==========================================

    /**
     * @param {HTMLInputElement} searchInput
     */
    function showSuggestions(searchInput) {

        /** @type {HTMLTableRowElement | null} */
        const row = searchInput.closest(".adjustment-item-row");

        if (!row) return;

        /** @type {HTMLSelectElement | null} */
        const select = row.querySelector(".product-select");

        if (!select) return;

        activeSearchInput = searchInput;

        const searchTerm = searchInput.value.trim().toLowerCase();

        const selectedProducts = getSelectedProducts(select);

        searchResultsList.replaceChildren();

        searchStatus.textContent = searchTerm
            ? `Search results for "${searchInput.value.trim()}"`
            : "Available products for selection.";

        const matchingOptions = Array.from(select.options).filter(option => {

            if (!option.value) return false;

            if (selectedProducts.includes(option.value)) return false;

            return option.text.toLowerCase().includes(searchTerm);
        });

        if (matchingOptions.length === 0) {

            const message = document.createElement("div");

            message.className = "product-search-no-results";

            message.textContent = searchTerm
                ? "No matching products found."
                : "No available products found.";

            searchResultsList.appendChild(message);

            return;
        }

        matchingOptions.forEach(option => {

            const result = document.createElement("div");

            result.className = "product-search-result";

            const name = document.createElement("span");

            name.className = "product-search-result-name";

            name.textContent = option.text;

            const button = document.createElement("button");

            button.type = "button";

            button.className = "product-search-result-btn";

            button.textContent = "Select Product";

            button.dataset.value = option.value;

            result.append(name, button);

            searchResultsList.appendChild(result);
        });
    }


    // ==========================================
    // 8. Add New Product Row
    // ==========================================

    function addItem() {

        const index = itemsContainer.querySelectorAll(
            ".adjustment-item-row"
        ).length;

        const row = document.createElement("tr");

        row.className = "adjustment-item-row";

        const productOptions = productOptionsTemplate.innerHTML;

        row.innerHTML = `
            <td>
                <div class="product-picker">

                    <input type="search"
                           class="adjustment-form-control product-search"
                           placeholder="Search product..."
                           autocomplete="off" />

                    <select name="Items[${index}].ProductId"
                            id="Items_${index}__ProductId"
                            class="product-select d-none">
                        ${productOptions}
                    </select>

                </div>

                <span class="field-validation-error"></span>
            </td>

            <td>
                <input name="Items[${index}].ActualQuantity"
                       id="Items_${index}__ActualQuantity"
                       type="number"
                       min="0"
                       step="0.001"
                       value="0"
                       class="adjustment-form-control adjustment-quantity"
                       required />
            </td>

            <td>
                <input name="Items[${index}].Notes"
                       id="Items_${index}__Notes"
                       maxlength="1000"
                       class="adjustment-form-control adjustment-notes"
                       placeholder="Optional notes" />
            </td>

            <td>
                <button type="button"
                        class="adjustment-remove-btn"
                        title="Remove Item">
                    <i class="bi bi-trash"></i>
                </button>
            </td>
        `;

        itemsContainer.appendChild(row);

        updateItemIndexes();

        /** @type {HTMLInputElement | null} */
        const searchInput = row.querySelector(".product-search");

        searchInput?.focus();
    }


    // ==========================================
    // 9. Remove Product Row
    // ==========================================

    /**
     * @param {HTMLButtonElement} button
     */
    function removeItem(button) {

        const rows = itemsContainer.querySelectorAll(
            ".adjustment-item-row"
        );

        if (rows.length <= 1) {

            alert("At least one product row is required.");

            return;
        }

        const row = button.closest(".adjustment-item-row");

        if (!row) return;

        if (activeSearchInput && row.contains(activeSearchInput)) {
            hideSearchResults();
        }

        row.remove();

        updateItemIndexes();
    }


    // ==========================================
    // 10. Add Product Button
    // ==========================================

    addItemBtn.addEventListener("click", addItem);


    // ==========================================
    // 11. Product Search Input
    // ==========================================

    itemsContainer.addEventListener("input", event => {

        if (!(event.target instanceof HTMLInputElement)) return;

        if (!event.target.classList.contains("product-search")) return;

        /** @type {HTMLTableRowElement | null} */
        const row = event.target.closest(".adjustment-item-row");

        if (!row) return;

        /** @type {HTMLSelectElement | null} */
        const select = row.querySelector(".product-select");

        if (select) {
            select.value = "";
        }

        showSuggestions(event.target);
    });


    // ==========================================
    // 12. Show Results on Focus
    // ==========================================

    itemsContainer.addEventListener("focusin", event => {

        if (!(event.target instanceof HTMLInputElement)) return;

        if (!event.target.classList.contains("product-search")) return;

        showSuggestions(event.target);
    });


    // ==========================================
    // 13. Select Product from External Results
    // ==========================================

    searchResultsList.addEventListener("click", event => {

        if (!(event.target instanceof Element)) return;

        /** @type {HTMLButtonElement | null} */
        const button = event.target.closest(
            ".product-search-result-btn"
        );

        if (!button || !activeSearchInput) return;

        /** @type {HTMLTableRowElement | null} */
        const row = activeSearchInput.closest(".adjustment-item-row");

        if (!row || !itemsContainer.contains(row)) {

            hideSearchResults();

            return;
        }

        /** @type {HTMLSelectElement | null} */
        const select = row.querySelector(".product-select");

        if (!select) return;

        const productId = button.dataset.value ?? "";

        const selectedProducts = getSelectedProducts(select);

        if (!productId || selectedProducts.includes(productId)) {

            alert("This product has already been selected.");

            showSuggestions(activeSearchInput);

            return;
        }

        select.value = productId;

        if (select.value !== productId) {

            alert("Unable to select this product.");

            return;
        }

        activeSearchInput.value =
            select.options[select.selectedIndex]?.text ?? "";

        hideSearchResults();
    });


    // ==========================================
    // 14. Remove Product Row
    // ==========================================

    itemsContainer.addEventListener("click", event => {

        if (!(event.target instanceof Element)) return;

        /** @type {HTMLButtonElement | null} */
        const removeButton = event.target.closest(
            ".adjustment-remove-btn"
        );

        if (removeButton) {
            removeItem(removeButton);
        }
    });


    // ==========================================
    // 15. Close Results on Outside Click
    // ==========================================

    document.addEventListener("click", event => {

        if (!(event.target instanceof Node)) return;

        const clickedSearchInput =
            event.target instanceof Element &&
            event.target.closest(".product-search");

        const clickedResults =
            searchResults.contains(event.target);

        if (!clickedSearchInput && !clickedResults) {
            hideSearchResults();
        }
    });


    // ==========================================
    // 16. Validate Before Submit
    // ==========================================

    adjustmentForm.addEventListener("submit", event => {

        /** @type {NodeListOf<HTMLTableRowElement>} */
        const rows = itemsContainer.querySelectorAll(
            ".adjustment-item-row"
        );

        /** @type {string[]} */
        const selectedProducts = [];

        if (rows.length === 0) {

            event.preventDefault();

            alert("Please add at least one product.");

            return;
        }

        for (const row of rows) {

            /** @type {HTMLSelectElement | null} */
            const select = row.querySelector(".product-select");

            /** @type {HTMLInputElement | null} */
            const searchInput = row.querySelector(".product-search");

            if (!select || !select.value) {

                event.preventDefault();

                alert(
                    "Please select a valid product from the search results."
                );

                searchInput?.focus();

                return;
            }

            if (selectedProducts.includes(select.value)) {

                event.preventDefault();

                alert(
                    "You cannot select the same product more than once."
                );

                searchInput?.focus();

                return;
            }

            selectedProducts.push(select.value);
        }
    });


    // ==========================================
    // 17. Initialize Existing Rows
    // ==========================================

    function initializeProductRows() {

        /** @type {NodeListOf<HTMLTableRowElement>} */
        const rows = itemsContainer.querySelectorAll(
            ".adjustment-item-row"
        );

        rows.forEach(row => {

            /** @type {HTMLSelectElement | null} */
            const select = row.querySelector(".product-select");

            /** @type {HTMLInputElement | null} */
            const searchInput = row.querySelector(".product-search");

            /** @type {HTMLInputElement | null} */
            const quantity = row.querySelector("input[type='number']");

            /** @type {HTMLInputElement | null} */
            const notes = row.querySelector("input[maxlength='1000']");

            if (select && searchInput && select.value) {

                searchInput.value =
                    select.options[select.selectedIndex]?.text ?? "";
            }

            quantity?.classList.add("adjustment-quantity");

            notes?.classList.add("adjustment-notes");
        });

        updateItemIndexes();
    }


    // ==========================================
    // 18. Initial Setup
    // ==========================================

    initializeProductRows();

}
