document.addEventListener("DOMContentLoaded", function () {

    const sidebar =
        document.getElementById("sidebar");

    const menuToggle =
        document.getElementById("menuToggle");

    const sidebarOverlay =
        document.getElementById("sidebarOverlay");

    if (!sidebar || !menuToggle || !sidebarOverlay) {
        return;
    }

    function abrirMenu() {

        sidebar.classList.add("open");

        sidebarOverlay.classList.add("active");

        menuToggle.setAttribute("aria-expanded", "true");

    }

    function fecharMenu() {

        sidebar.classList.remove("open");

        sidebarOverlay.classList.remove("active");

        menuToggle.setAttribute("aria-expanded", "false");

    }

    menuToggle.addEventListener("click", function () {

        if (sidebar.classList.contains("open")) {

            fecharMenu();

        } else {

            abrirMenu();

        }

    });

    sidebarOverlay.addEventListener("click", fecharMenu);

    document.addEventListener("keydown", function (event) {

        if (event.key === "Escape") {

            fecharMenu();

        }

    });

    window.addEventListener("resize", function () {

        if (window.innerWidth > 991) {

            fecharMenu();

        }

    });

});