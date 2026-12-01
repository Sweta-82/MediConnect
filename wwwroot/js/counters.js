// ==========================================================================
// MediConnect Animated Statistics Counters (GSAP + ScrollTrigger)
// Uses actual database values stored in data-target; safe fallback on load.
// ==========================================================================

(function () {
    "use strict";

    if (typeof gsap === "undefined") {
        return;
    }

    const prefersReducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    if (prefersReducedMotion) {
        return;
    }

    document.addEventListener("DOMContentLoaded", function () {
        const counters = document.querySelectorAll(".js-counter[data-target]");
        if (!counters.length) return;

        counters.forEach(function (el) {
            const target = parseInt(el.getAttribute("data-target") || "0", 10);
            if (isNaN(target) || target <= 0) {
                el.textContent = "0";
                return;
            }

            const obj = { val: 0 };
            const config = {
                val: target,
                duration: 1.4,
                ease: "power2.out",
                onUpdate: function () {
                    el.textContent = Math.round(obj.val).toLocaleString();
                },
                onComplete: function () {
                    el.textContent = target.toLocaleString();
                }
            };

            if (typeof ScrollTrigger !== "undefined") {
                config.scrollTrigger = {
                    trigger: el,
                    start: "top 90%",
                    once: true
                };
            }

            gsap.to(obj, config);
        });
    });
})();
