
document.addEventListener("DOMContentLoaded", function () {

    // =========================================
    // DOM Elements
    // =========================================

    const form = document.getElementById("salesInvoiceEditForm");
    const itemsBody = document.getElementById("invoiceItemsBody");
    const invoiceDiscountInput = document.getElementById("invoiceDiscount");
    const summaryItemCount = document.getElementById("summaryItemCount");
    const summaryQuantity = document.getElementById("summaryQuantity");
    const summarySubtotal = document.getElementById("summarySubtotal");
    const summaryDiscount = document.getElementById("summaryDiscount");
    const summaryTax = document.getElementById("summaryTax");
    const summaryTotal = document.getElementById("summaryTotal");
    const saveButton = document.getElementById("saveInvoiceButton");

    if (!form || !itemsBody) {
        return;
    }

    // =========================================
    // Helper Functions
    // =========================================

    function getNumber(value) {

        const number = parseFloat(value);

        return Number.isFinite(number) ? number : 0;
    }

    function formatNumber(value, decimals = 2) {

        return value.toLocaleString("en-US", {
            minimumFractionDigits: decimals,
            maximumFractionDigits: decimals
        });
    }

    function getInputValue(row, selector) {

        const input = row.querySelector(selector);

        return input ? getNumber(input.value) : 0;
    }

    function updateText(element, value, decimals = 2) {

        if (element) {
            element.textContent = formatNumber(value, decimals);
        }
    }

    // =========================================
    // Calculate Invoice
    // =========================================

    function calculateInvoice() {

        const rows = itemsBody.querySelectorAll(".invoice-item-row");

        let subtotal = 0;
        let totalItemDiscount = 0;
        let totalTax = 0;
        let totalQuantity = 0;

        let selectedProducts = 0;

        rows.forEach(function (row) {

            const quantity = getInputValue(
                row,
                ".item-quantity"
            );

            const unitPrice = getInputValue(
                row,
                ".item-price"
            );

            const itemDiscount = getInputValue(
                row,
                ".item-discount"
            );

            const taxAmount = getInputValue(
                row,
                ".item-tax-value"
            );

            // Calculate item subtotal

            const itemSubtotal = quantity * unitPrice;

            // Calculate item total

            const lineTotal =
                itemSubtotal - itemDiscount + taxAmount;

            // Update invoice calculations

            subtotal += itemSubtotal;

            totalItemDiscount += itemDiscount;

            totalTax += taxAmount;

            totalQuantity += quantity;

            if (quantity > 0) {
                selectedProducts++;
            }

            // Update displayed line total

            const lineTotalElement = row.querySelector(
                ".line-total"
            );

            const lineTotalInput = row.querySelector(
                ".item-line-total"
            );

            updateText(lineTotalElement, lineTotal);

            if (lineTotalInput) {
                lineTotalInput.value = lineTotal.toFixed(2);
            }

        });

        // =====================================
        // Invoice Level Discount
        // =====================================

        const invoiceDiscount = getNumber(
            invoiceDiscountInput?.value
        );

        const totalDiscount =
            totalItemDiscount + invoiceDiscount;

        // =====================================
        // Final Invoice Total
        // =====================================

        const totalAmount =
            subtotal - totalDiscount + totalTax;

        // =====================================
        // Update Summary
        // =====================================

        updateText(summaryItemCount, selectedProducts, 0);

        updateText(summaryQuantity, totalQuantity, 3);

        updateText(summarySubtotal, subtotal);

        updateText(summaryDiscount, totalDiscount);

        updateText(summaryTax, totalTax);

        updateText(summaryTotal, totalAmount);

    }

    // =========================================
    // Input Events
    // =========================================

    itemsBody.addEventListener("input", function (event) {

        if (
            event.target.matches(
                ".item-quantity, .item-price, .item-discount"
            )
        ) {
            calculateInvoice();
        }

    });

    // =========================================
    // Invoice Discount Event
    // =========================================

    if (invoiceDiscountInput) {

        invoiceDiscountInput.addEventListener(
            "input",
            calculateInvoice
        );

    }

    // =========================================
    // Form Submission
    // =========================================

    form.addEventListener("submit", function (event) {

        const rows = itemsBody.querySelectorAll(".invoice-item-row");

        if (rows.length === 0) {

            event.preventDefault();

            alert("Invoice must contain at least one item.");

            return;
        }

        let isValid = true;

        rows.forEach(function (row) {

            const quantity = getInputValue(
                row,
                ".item-quantity"
            );

            const unitPrice = getInputValue(
                row,
                ".item-price"
            );

            const discount = getInputValue(
                row,
                ".item-discount"
            );

            const itemSubtotal = quantity * unitPrice;

            if (
                quantity <= 0 ||
                unitPrice < 0 ||
                discount < 0 ||
                discount > itemSubtotal
            ) {
                isValid = false;
            }

        });

        if (getNumber(invoiceDiscountInput?.value) < 0) {
            isValid = false;
        }

        if (!isValid) {

            event.preventDefault();

            alert(
                "Please check quantities, prices and discounts before saving."
            );

            return;
        }

        if (saveButton) {

            saveButton.disabled = true;

            saveButton.innerHTML =
                '<span class="spinner-border spinner-border-sm me-2"></span>' +
                'Saving...';

        }

    });

    // =========================================
    // Initial Calculation
    // =========================================

    calculateInvoice();

});
