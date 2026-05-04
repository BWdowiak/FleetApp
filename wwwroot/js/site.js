// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener("DOMContentLoaded", function () {
    const toggleButton = document.getElementById("darkModeToggle");
    const body = document.body;
    const navbar = document.querySelector("nav.navbar");

    // Sprawdzenie zapisanego motywu w pamięci przeglądarki
    const currentTheme = localStorage.getItem("theme");

    // Jeśli zapisano ciemny motyw, włącz go na start
    if (currentTheme === "dark") {
        enableDarkMode();
    }

    // Obsługa kliknięcia w przycisk
    if (toggleButton) {
        toggleButton.addEventListener("click", function () {
            if (body.classList.contains("dark-mode")) {
                disableDarkMode();
            } else {
                enableDarkMode();
            }
        });
    }

    function enableDarkMode() {
        body.classList.add("dark-mode");
        localStorage.setItem("theme", "dark");
        
        // Zmiana ikony i stylu przycisku na żółty
        if (toggleButton) {
            toggleButton.innerText = "☀️";
            toggleButton.classList.remove("btn-outline-dark");
            toggleButton.classList.add("btn-warning");
        }

        // Dostosowanie paska nawigacji
        if (navbar) {
            navbar.classList.remove("navbar-light", "bg-white");
            navbar.classList.add("navbar-dark");
        }
    }

    function disableDarkMode() {
        body.classList.remove("dark-mode");
        localStorage.setItem("theme", "light");
        
        // Zmiana ikony i stylu przycisku z powrotem
        if (toggleButton) {
            toggleButton.innerText = "🌙";
            toggleButton.classList.remove("btn-warning");
            toggleButton.classList.add("btn-outline-dark");
        }

        // Dostosowanie paska nawigacji
        if (navbar) {
            navbar.classList.remove("navbar-dark");
            navbar.classList.add("navbar-light", "bg-white");
        }
    }
});