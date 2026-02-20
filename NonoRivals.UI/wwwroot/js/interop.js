(function () {
    const STORAGE_KEY = "nono.theme";
    const DEFAULT_THEME = "light";

    function normalizeTheme(value) {
        if (!value || typeof value !== "string") return null;
        return value.trim().toLowerCase();
    }

    function getAttributeTheme() {
        return normalizeTheme(document.documentElement.getAttribute("data-theme"));
    }

    function setAttributeTheme(theme) {
        document.documentElement.setAttribute("data-theme", theme);
    }

    function getStoredTheme() {
        try {
            return normalizeTheme(localStorage.getItem(STORAGE_KEY));
        } catch {
            return null;
        }
    }

    function setStoredTheme(theme) {
        try {
            localStorage.setItem(STORAGE_KEY, theme);
        } catch {
            // ignore
        }
    }

    function applyTheme(theme) {
        const t = normalizeTheme(theme) || DEFAULT_THEME;
        setAttributeTheme(t);
        setStoredTheme(t);
        return t;
    }

    window.nonoTheme = {
        get: function () {
            return getStoredTheme() || getAttributeTheme() || DEFAULT_THEME;
        },
        set: function (theme) {
            return applyTheme(theme);
        },
        init: function () {
            return applyTheme(getStoredTheme() || getAttributeTheme() || DEFAULT_THEME);
        }
    };
})();