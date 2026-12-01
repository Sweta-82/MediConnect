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

    // Auth Modal (Login / Create Account popup)
    window.mcSwitchAuthTab = function (mode) {
        const isRegister = mode === "register";
        const loginPane = document.getElementById("authPaneLogin");
        const regPane = document.getElementById("authPaneRegister");
        const tabLogin = document.getElementById("authTabLogin");
        const tabReg = document.getElementById("authTabRegister");
        const title = document.getElementById("authModalTitle");

        if (loginPane) loginPane.classList.toggle("d-none", isRegister);
        if (regPane) regPane.classList.toggle("d-none", !isRegister);
        if (tabLogin) {
            tabLogin.classList.toggle("is-active", !isRegister);
            tabLogin.setAttribute("aria-selected", !isRegister ? "true" : "false");
        }
        if (tabReg) {
            tabReg.classList.toggle("is-active", isRegister);
            tabReg.setAttribute("aria-selected", isRegister ? "true" : "false");
        }
        if (title) {
            title.innerHTML = isRegister
                ? 'Join <span class="font-cormorant fst-italic" style="color: #FFD6D2;">MediConnect.</span>'
                : 'Welcome <span class="font-cormorant fst-italic" style="color: #FFD6D2;">back.</span>';
        }
    };

    window.mcOpenAuthModal = function (mode) {
        const modalEl = document.getElementById("authModal");
        if (!modalEl || typeof bootstrap === "undefined") return false;
        window.mcSwitchAuthTab(mode);
        const instance = bootstrap.Modal.getOrCreateInstance(modalEl);
        instance.show();
        return true;
    };

    document.addEventListener("click", function (e) {
        if (e.defaultPrevented || e.button !== 0 || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) {
            return;
        }
        const link = e.target && e.target.closest ? e.target.closest("a[href]") : null;
        if (!link) return;

        const modalEl = document.getElementById("authModal");
        if (!modalEl) return;

        // Avoid intercepting links already inside standalone auth pages when user wants normal link
        let path = "";
        try {
            path = new URL(link.href, window.location.origin).pathname.toLowerCase();
        } catch {
            return;
        }

        if (path === "/account/login" || path === "/account/register") {
            const currentPath = window.location.pathname.toLowerCase();
            if (currentPath === path) return;
            e.preventDefault();
            window.mcOpenAuthModal(path === "/account/register" ? "register" : "login");
        }
    });
})();
