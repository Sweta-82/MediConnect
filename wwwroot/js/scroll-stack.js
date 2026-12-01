/**
 * ScrollStack - Sticky layered card stack with progressive depth scale and shading.
 */
(function () {
    "use strict";

    var reduceMotion = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    function clamp(val, min, max) {
        return Math.min(max, Math.max(min, val));
    }

    function ensureShade(card) {
        if (!card.querySelector(":scope > .scroll-stack-card__shade")) {
            var shade = document.createElement("div");
            shade.className = "scroll-stack-card__shade";
            shade.setAttribute("aria-hidden", "true");
            card.appendChild(shade);
        }
    }

    function initStack(stack) {
        var inner = stack.querySelector(":scope > .scroll-stack__inner") || stack;
        var slots = Array.from(inner.querySelectorAll(":scope > .scroll-stack__slot"));
        if (!slots.length) return null;

        slots.forEach(function (slot, i) {
            slot.style.setProperty("--stack-i", String(i));
            slot.style.zIndex = String(10 + i);
            var card = slot.querySelector(":scope > .scroll-stack-card");
            if (card) ensureShade(card);
        });

        function update() {
            var visibleSlots = slots.filter(function (slot) {
                return slot.offsetParent !== null && getComputedStyle(slot).display !== "none";
            });

            var vh = window.innerHeight || 800;

            visibleSlots.forEach(function (slot, idx) {
                var card = slot.querySelector(":scope > .scroll-stack-card");
                if (!card) return;

                var baseTop = Math.round(92 + Math.min(idx, 5) * 20);
                var cardH = card.offsetHeight || 320;
                var stickyTop = cardH > vh - 120 ? Math.max(24, vh - cardH - 28) : baseTop;
                slot.style.top = stickyTop + "px";

                if (reduceMotion || idx === visibleSlots.length - 1) {
                    card.style.transform = "";
                    card.style.setProperty("--scroll-stack-dim", "0");
                    return;
                }

                var nextSlot = visibleSlots[idx + 1];
                var slotRect = slot.getBoundingClientRect();
                var nextRect = nextSlot.getBoundingClientRect();

                // Measure how far the next card has risen over this card
                var triggerStart = stickyTop + cardH * 0.72;
                var overlapDist = triggerStart - nextRect.top;
                var totalTravel = Math.max(120, cardH * 0.65);
                var p = clamp(overlapDist / totalTravel, 0, 1);

                // Factor in stacked cards further ahead for subtle cumulative depth
                var scale = 1 - p * 0.045;
                var yLift = -p * 6;
                var dim = p * 0.14;

                if (slotRect.top <= stickyTop + 4) {
                    card.style.transform = "translate3d(0, " + yLift.toFixed(2) + "px, 0) scale(" + scale.toFixed(4) + ")";
                    card.style.setProperty("--scroll-stack-dim", dim.toFixed(3));
                } else {
                    card.style.transform = "";
                    card.style.setProperty("--scroll-stack-dim", "0");
                }
            });
        }

        return { update: update };
    }

    document.addEventListener("DOMContentLoaded", function () {
        // Also ensure standalone cards have subtle physical sheen if styled with scroll-stack-card
        document.querySelectorAll(".scroll-stack-card").forEach(ensureShade);

        var stacks = Array.from(document.querySelectorAll(".scroll-stack"))
            .map(initStack)
            .filter(Boolean);

        if (!stacks.length) return;

        var ticking = false;
        function scheduleUpdate() {
            if (ticking) return;
            ticking = true;
            requestAnimationFrame(function () {
                ticking = false;
                stacks.forEach(function (s) { s.update(); });
            });
        }

        window.addEventListener("scroll", scheduleUpdate, { passive: true });
        window.addEventListener("resize", scheduleUpdate, { passive: true });
        window.addEventListener("mc:stack-refresh", scheduleUpdate);
        scheduleUpdate();
    });
})();
