/* =========================================================
   UNIVERSITY ATTENDANCE SYSTEM
   DASHBOARD JAVASCRIPT
========================================================= */

document.addEventListener("DOMContentLoaded", function () {

    const sidebar = document.getElementById("dashboardSidebar");
    const sidebarToggle = document.getElementById("sidebarToggle");
    const sidebarOverlay = document.getElementById("sidebarOverlay");

    const themeToggle = document.getElementById("themeToggle");


    /* =====================================================
       SIDEBAR TOGGLE
    ===================================================== */

    if (sidebarToggle) {

        sidebarToggle.addEventListener("click", function () {

            sidebar.classList.toggle("open");

            sidebarOverlay.classList.toggle("active");

        });

    }


    /* =====================================================
       CLOSE SIDEBAR WHEN CLICKING OVERLAY
    ===================================================== */

    if (sidebarOverlay) {

        sidebarOverlay.addEventListener("click", function () {

            sidebar.classList.remove("open");

            sidebarOverlay.classList.remove("active");

        });

    }


    /* =====================================================
       THEME MANAGEMENT
    ===================================================== */

    const savedTheme = localStorage.getItem("dashboard-theme");


    if (savedTheme) {

        document.documentElement.setAttribute(
            "data-theme",
            savedTheme
        );

        updateThemeIcon(savedTheme);

    }


    if (themeToggle) {

        themeToggle.addEventListener("click", function () {

            const currentTheme =
                document.documentElement.getAttribute("data-theme");


            const newTheme =
                currentTheme === "light"
                    ? "dark"
                    : "light";


            document.documentElement.setAttribute(
                "data-theme",
                newTheme
            );


            localStorage.setItem(
                "dashboard-theme",
                newTheme
            );


            updateThemeIcon(newTheme);

        });

    }


    function updateThemeIcon(theme) {

        if (!themeToggle) return;


        const icon =
            themeToggle.querySelector("i");


        if (!icon) return;


        if (theme === "light") {

            icon.className =
                "fa-solid fa-sun";

        } else {

            icon.className =
                "fa-solid fa-moon";

        }

    }

});