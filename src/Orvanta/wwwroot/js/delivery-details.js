
document.addEventListener("DOMContentLoaded", function () {

    // =====================================
    // Reason Forms (Mark Failed / Cancel)
    // =====================================

    const reasonForms = document.querySelectorAll(".reason-form");

    reasonForms.forEach(function (form) {

        form.addEventListener("submit", function (event) {

            event.preventDefault();

            const reasonInput = form.querySelector(
                'input[name="reason"]'
            );

            if (!reasonInput) {
                return;
            }

            const isCancel = form.action.includes("/Cancel");

            const message = isCancel
                ? "Enter the cancellation reason:"
                : "Enter the reason for delivery failure:";

            const reason = prompt(message);

            if (reason === null || reason.trim() === "") {
                return;
            }

            const confirmed = confirm(
                "Are you sure you want to continue?"
            );

            if (!confirmed) {
                return;
            }

            reasonInput.value = reason.trim();

            form.submit();

        });

    });

});
