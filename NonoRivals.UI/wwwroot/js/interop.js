(function () {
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

    function applyTheme(theme) {
        const t = normalizeTheme(theme) || DEFAULT_THEME;
        setAttributeTheme(t);
        return t;
    }

    window.nonoTheme = {
        get: function () {
            return getAttributeTheme() || DEFAULT_THEME;
        },
        set: function (theme) {
            return applyTheme(theme);
        },
        init: function () {
            return applyTheme(getAttributeTheme() || DEFAULT_THEME);
        }
    };
})();
