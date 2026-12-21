
document.addEventListener("DOMContentLoaded", function () {

    const purchaseOrderSelect = document.getElementById("purchaseOrderSelect");
    const itemsBody = document.getElementById("receiptItemsBody");

    const itemsTableContainer = document.getElementById("itemsTableContainer");
    const emptyItems = document.getElementById("emptyItems");
    const noRemainingItems = document.getElementById("noRemainingItems");

    const itemsLoading = document.getElementById("itemsLoading");
    const itemsError = document.getElementById("itemsError");
    const itemsCount = document.getElementById("itemsCount");

    const form = document.getElementById("goodsReceiptForm");

    let loadedItems = [];

    purchaseOrderSelect.addEventListener("change", async function () {

        const purchaseOrderId = this.value;

        resetItems();

        if (!purchaseOrderId) {
            return;
        }

        itemsLoading.classList.remove("d-none");

        try {
            const url = `/GoodsReceipt/GetPurchaseOrderItems?purchaseOrderId=${encodeURIComponent(purchaseOrderId)}`;

            const response = await fetch(url);

            if (!response.ok) {
                throw new Error("Unable to load purchase order items.");
            }

            const data = await response.json();

            loadedItems = Array.isArray(data) ? data : [];

            renderItems(loadedItems);

        } catch (error) {
            itemsError.textContent = error.message;
            itemsError.classList.remove("d-none");
        } finally {
            itemsLoading.classList.add("d-none");
        }
    });

    function resetItems() {
        itemsBody.innerHTML = "";

        loadedItems = [];

        itemsTableContainer.classList.add("d-none");
        emptyItems.classList.remove("d-none");
        noRemainingItems.classList.add("d-none");

        itemsError.classList.add("d-none");
        itemsCount.textContent = "0 Items";
    }

    function renderItems(items) {

        itemsBody.innerHTML = "";

        if (!items.length) {
            emptyItems.classList.remove("d-none");
            itemsCount.textContent = "0 Items";
            return;
        }

        const availableItems = items.filter(item =>
            Number(item.remainingQuantity) > 0
        );

        if (!availableItems.length) {
            emptyItems.classList.add("d-none");
            noRemainingItems.classList.remove("d-none");
            itemsCount.textContent = "0 Items";
            return;
        }

        emptyItems.classList.add("d-none");
        noRemainingItems.classList.add("d-none");
        itemsTableContainer.classList.remove("d-none");

        itemsCount.textContent = `${availableItems.length} Items`;

        availableItems.forEach((item, index) => {

            const row = document.createElement("tr");

            const productCell = document.createElement("td");

            const productName = document.createElement("span");
            productName.className = "gr-product-name";
            productName.textContent = item.productName ?? "";

            const sku = document.createElement("span");
            sku.className = "gr-product-sku";
            sku.textContent = item.sku ?? "";

            productCell.append(productName, sku);

            row.appendChild(productCell);

            row.appendChild(createTextCell(item.orderedQuantity));
            row.appendChild(createTextCell(item.previouslyReceivedQuantity));
            row.appendChild(createTextCell(item.remainingQuantity));

            const quantityCell = document.createElement("td");

            const quantityInput = document.createElement("input");
            quantityInput.type = "number";
            quantityInput.className = "form-control gr-quantity-input";
            quantityInput.min = "0.001";
            quantityInput.max = item.remainingQuantity;
            quantityInput.step = "0.001";
            quantityInput.value = "0";

            quantityInput.name = `Items[${index}].ReceivedQuantity`;

            quantityCell.appendChild(quantityInput);

            row.appendChild(quantityCell);

            const notesCell = document.createElement("td");

            const notesInput = document.createElement("input");
            notesInput.type = "text";
            notesInput.className = "form-control gr-item-notes";
            notesInput.placeholder = "Optional notes";
            notesInput.name = `Items[${index}].Notes`;

            notesCell.appendChild(notesInput);

            row.appendChild(notesCell);

            row.appendChild(createHiddenInput(
                `Items[${index}].PurchaseOrderItemId`,
                item.purchaseOrderItemId
            ));

            row.appendChild(createHiddenInput(
                `Items[${index}].ProductId`,
                item.productId
            ));

            itemsBody.appendChild(row);
        });
    }

    function createTextCell(value) {
        const cell = document.createElement("td");
        cell.textContent = value ?? 0;
        return cell;
    }

    function createHiddenInput(name, value) {
        const input = document.createElement("input");

        input.type = "hidden";
        input.name = name;
        input.value = value ?? "";

        const cell = document.createElement("td");
        cell.classList.add("d-none");
        cell.appendChild(input);

        return cell;
    }

    form.addEventListener("submit", function (event) {

        const rows = itemsBody.querySelectorAll("tr");

        if (rows.length === 0) {
            event.preventDefault();
            alert("Please select a purchase order with available items.");
            return;
        }

        let hasValidQuantity = false;
        let invalidQuantity = false;

        rows.forEach(row => {

            const quantityInput = row.querySelector(
                'input[name$=".ReceivedQuantity"]'
            );

            const quantity = Number(quantityInput.value);
            const max = Number(quantityInput.max);

            if (quantity > 0) {
                hasValidQuantity = true;
            }

            if (quantity < 0 || quantity > max) {
                invalidQuantity = true;
            }
        });

        if (!hasValidQuantity || invalidQuantity) {
            event.preventDefault();
            alert("Enter a valid receiving quantity for at least one product. Quantity cannot exceed the remaining quantity.");
        }
    });

});
