
"use strict";

/* =====================================
   OPEN REJECTION MODAL
===================================== */

function openRejectModal() {

    const modal = document.getElementById("rejectModal");

    if (!modal) return;

    modal.classList.add("show");
    document.body.style.overflow = "hidden";

    const textarea = document.getElementById("rejectionReason");

    if (textarea) {
        textarea.focus();
    }
}


/* =====================================
   CLOSE REJECTION MODAL
===================================== */

function closeRejectModal(event) {

    const modal = document.getElementById("rejectModal");

    if (!modal) return;

    // If called by clicking the modal background
    if (event && event.target !== modal) {
        return;
    }

    modal.classList.remove("show");
    document.body.style.overflow = "";

    const textarea = document.getElementById("rejectionReason");

    if (textarea) {
        textarea.value = "";
        textarea.setCustomValidity("");
    }
}


/* =====================================
   KEYBOARD EVENTS
===================================== */

document.addEventListener("keydown", function (event) {

    if (event.key === "Escape") {

        const modal = document.getElementById("rejectModal");

        if (modal && modal.classList.contains("show")) {
            closeRejectModal();
        }
    }

});


/* =====================================
   FORM VALIDATION & CONFIRMATION
===================================== */

document.addEventListener("DOMContentLoaded", function () {

    // Confirmation for workflow actions
    const forms = document.querySelectorAll("[data-confirm]");

    forms.forEach(function (form) {

        form.addEventListener("submit", function (event) {

            const message = form.getAttribute("data-confirm");

            if (message && !window.confirm(message)) {
                event.preventDefault();
            }

        });

    });


    // Rejection form validation
    const rejectionForm = document.querySelector("#rejectModal form");

    const rejectionReason = document.getElementById("rejectionReason");

    if (rejectionForm && rejectionReason) {

        rejectionForm.addEventListener("submit", function (event) {

            const reason = rejectionReason.value.trim();

            if (!reason) {

                event.preventDefault();

                rejectionReason.setCustomValidity(
                    "Please provide a rejection reason."
                );

                rejectionReason.reportValidity();
                rejectionReason.focus();

                return;
            }

            rejectionReason.setCustomValidity("");
            rejectionReason.value = reason;

        });


        rejectionReason.addEventListener("input", function () {
            rejectionReason.setCustomValidity("");
        });

    }

});
