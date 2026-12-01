// ==========================================================================
// MediConnect Global Interactions
// ==========================================================================

(function () {
    "use strict";

    // Header scroll elevation state
    const header = document.getElementById("mcHeader");
    if (header) {
        const updateHeader = () => {
            if (window.scrollY > 24) {
                header.classList.add("is-scrolled");
            } else {
                header.classList.remove("is-scrolled");
            }
        };
        updateHeader();
        window.addEventListener("scroll", updateHeader, { passive: true });
    }

    // Password visibility toggle helper (used by Login, Register, Profile)
    window.mcTogglePassword = function (inputId, toggleBtn) {
        const input = document.getElementById(inputId);
        if (!input) return;

        const isPassword = input.type === "password";
        input.type = isPassword ? "text" : "password";
        if (toggleBtn) {
            toggleBtn.textContent = isPassword ? "Hide" : "Show";
            toggleBtn.setAttribute("aria-pressed", isPassword ? "true" : "false");
        }
    };
})();
