(function () {
    'use strict';

    const THEME_KEY = 'preferred-theme';
    const DARK_THEME = 'dark';
    const LIGHT_THEME = 'light';

    // Get stored theme or default to light
    function getStoredTheme() {
        return localStorage.getItem(THEME_KEY);
    }

    // Get preferred theme (stored or system preference)
    function getPreferredTheme() {
        const storedTheme = getStoredTheme();
        if (storedTheme) {
            return storedTheme;
        }
        return window.matchMedia('(prefers-color-scheme: dark)').matches ? DARK_THEME : LIGHT_THEME;
    }

    // Set theme
    function setTheme(theme) {
        document.documentElement.setAttribute('data-theme', theme);
        localStorage.setItem(THEME_KEY, theme);
        updateThemeIcon(theme);
    }

    // Update theme toggle icon
    function updateThemeIcon(theme) {
        const themeToggle = document.getElementById('theme-toggle');
        if (themeToggle) {
            const icon = themeToggle.querySelector('i');
            if (icon) {
                icon.className = theme === DARK_THEME ? 'bi bi-sun-fill' : 'bi bi-moon-fill';
            }
        }
    }

    // Toggle theme
    function toggleTheme() {
        const currentTheme = getStoredTheme() || getPreferredTheme();
        const newTheme = currentTheme === DARK_THEME ? LIGHT_THEME : DARK_THEME;
        setTheme(newTheme);
    }

    // Apply theme on page load (before DOM is ready to prevent flash)
    setTheme(getPreferredTheme());

    // Add event listener when DOM is ready
    window.addEventListener('DOMContentLoaded', function () {
        const themeToggle = document.getElementById('theme-toggle');
        if (themeToggle) {
            themeToggle.addEventListener('click', toggleTheme);
        }

        // Listen for system theme changes
        window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', function (e) {
            if (!getStoredTheme()) {
                setTheme(e.matches ? DARK_THEME : LIGHT_THEME);
            }
        });
    });
})();
