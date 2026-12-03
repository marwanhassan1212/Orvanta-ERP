
"use strict";

document.addEventListener("DOMContentLoaded", () => {

    initializeSidebarNavigation();
    initializeTooltips();
    initializeDropdowns();

});


/* =========================================================
   SIDEBAR NAVIGATION
========================================================= */

function initializeSidebarNavigation() {

    const sidebarLinks = document.querySelectorAll(
        ".orvanta-nav-link"
    );

    sidebarLinks.forEach(link => {

        link.addEventListener("click", () => {

            sidebarLinks.forEach(item => {
                item.classList.remove("active");
            });

            link.classList.add("active");

        });

    });

}


/* =========================================================
   BOOTSTRAP TOOLTIPS
========================================================= */

function initializeTooltips() {

    const tooltipElements = document.querySelectorAll(
        '[data-bs-toggle="tooltip"]'
    );

    tooltipElements.forEach(element => {

        new bootstrap.Tooltip(element);

    });

}


/* =========================================================
   BOOTSTRAP DROPDOWNS
========================================================= */

function initializeDropdowns() {

    const dropdownElements = document.querySelectorAll(
        '[data-bs-toggle="dropdown"]'
    );

    dropdownElements.forEach(element => {

        bootstrap.Dropdown.getOrCreateInstance(element);

    });

}
