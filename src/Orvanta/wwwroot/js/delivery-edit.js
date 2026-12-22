
document.addEventListener("DOMContentLoaded", function () {

    const form = document.getElementById("deliveryEditForm");
    const saveButton = document.getElementById("saveDeliveryBtn");
    const quantityInputs = document.querySelectorAll(".quantity-input");

    const notesInput = document.getElementById("Notes");
    const notesCounter = document.getElementById("notesCounter");

    // ==============================
    // Notes Character Counter
    // ==============================

    function updateNotesCounter() {
        if (!notesInput || !notesCounter) return;

        notesCounter.textContent =
            `${notesInput.value.length} / 1000`;
    }

    if (notesInput) {
        notesInput.addEventListener("input", updateNotesCounter);
        updateNotesCounter();
    }

    // ==============================
    // Quantity Validation
    // ==============================

    function validateQuantity(input) {

        const quantity = Number(input.value);
        const remaining = Number(input.dataset.remaining);

        const errorContainer =
            input.parentElement.querySelector(".field-error");

        let errorMessage = "";

        if (input.value.trim() === "" || !Number.isFinite(quantity)) {
            errorMessage = "Quantity is required.";
        }
        else if (quantity < 0.001) {
            errorMessage = "Minimum quantity is 0.001.";
        }
        else if (quantity > remaining) {
            errorMessage =
                `Quantity cannot exceed ${remaining.toFixed(3)}.`;
        }

        input.classList.toggle("is-invalid", !!errorMessage);

        if (errorContainer) {
            errorContainer.textContent = errorMessage;
        }

        return !errorMessage;
    }

    quantityInputs.forEach(input => {

        input.addEventListener("input", function () {
            validateQuantity(input);
        });

        input.addEventListener("change", function () {
            validateQuantity(input);
        });

    });

    // ==============================
    // Form Submission
    // ==============================

    if (form) {

        form.addEventListener("submit", function (event) {

            let isValid = true;

            quantityInputs.forEach(input => {

                if (!validateQuantity(input)) {
                    isValid = false;
                }

            });

            // Check native HTML validation
            if (!form.checkValidity()) {
                isValid = false;
                form.reportValidity();
            }

            if (!isValid) {
                event.preventDefault();

                const firstInvalid =
                    form.querySelector(".is-invalid");

                if (firstInvalid) {
                    firstInvalid.scrollIntoView({
                        behavior: "smooth",
                        block: "center"
                    });

                    firstInvalid.focus();
                }

                return;
            }

            if (saveButton) {
                saveButton.disabled = true;

                saveButton.innerHTML = `
                    <span class="spinner-border spinner-border-sm me-2"
                          aria-hidden="true"></span>
                    Saving Changes...
                `;
            }

        });

    }

});
