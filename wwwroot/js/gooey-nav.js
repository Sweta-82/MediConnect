/**
 * GooeyNav & Gooey Button Liquid Interaction Engine
 */
(function () {
    "use strict";

    var reduceMotion = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    function noise(n) {
        return n / 2 - Math.random() * n;
    }

    function getXY(distance, pointIndex, totalPoints) {
        var angle = ((360 + noise(8)) / totalPoints) * pointIndex * (Math.PI / 180);
        return [distance * Math.cos(angle), distance * Math.sin(angle)];
    }

    function spawnParticles(element, count) {
        if (reduceMotion || !element) return;
        var particleDistances = [56, 12];
        var particleR = 75;
        var animationTime = 620;

        for (var i = 0; i < count; i++) {
            var time = animationTime * 1.4 + noise(240);
            var rotate = noise(particleR / 6);
            var start = getXY(particleDistances[0], count - i, count);
            var end = getXY(particleDistances[1] + noise(8), count - i, count);
            var scale = 0.7 + Math.random() * 0.55;

            var particle = document.createElement("span");
            var point = document.createElement("span");
            particle.className = "gooey-particle";
            particle.style.setProperty("--start-x", start[0].toFixed(1) + "px");
            particle.style.setProperty("--start-y", start[1].toFixed(1) + "px");
            particle.style.setProperty("--end-x", end[0].toFixed(1) + "px");
            particle.style.setProperty("--end-y", end[1].toFixed(1) + "px");
            particle.style.setProperty("--time", time.toFixed(0) + "ms");
            particle.style.setProperty("--scale", scale.toFixed(2));
            particle.style.setProperty("--rotate", (rotate > 0 ? (rotate + particleR / 14) * 8 : (rotate - particleR / 14) * 8).toFixed(1) + "deg");

            point.className = "gooey-point";
            point.style.setProperty("--time", time.toFixed(0) + "ms");
            point.style.setProperty("--scale", scale.toFixed(2));
            particle.appendChild(point);
            element.appendChild(particle);

            (function (node, ms) {
                setTimeout(function () {
                    if (node.parentNode) node.parentNode.removeChild(node);
                }, ms + 60);
            })(particle, time);
        }
    }

    function initGooeyNav(container) {
        var filterEl = container.querySelector(".effect.filter");
        var textEl = container.querySelector(".effect.text");
        var items = Array.from(container.querySelectorAll("nav.gooey-nav li"));
        if (!filterEl || !textEl || !items.length) return;

        var initialIdx = parseInt(container.dataset.initialActive || "-1", 10);
        var activeIdx = initialIdx >= 0 && initialIdx < items.length ? initialIdx : -1;

        function moveEffectTo(li, emitBurst) {
            if (!li || window.innerWidth <= 900) {
                filterEl.classList.remove("is-visible");
                textEl.classList.remove("is-visible");
                return;
            }
            var cRect = container.getBoundingClientRect();
            var iRect = li.getBoundingClientRect();
            var left = iRect.left - cRect.left;
            var top = iRect.top - cRect.top;

            [filterEl, textEl].forEach(function (el) {
                el.style.left = left + "px";
                el.style.top = top + "px";
                el.style.width = iRect.width + "px";
                el.style.height = iRect.height + "px";
                el.classList.add("is-visible");
            });

            textEl.textContent = li.textContent.trim();
            if (emitBurst) {
                spawnParticles(filterEl, 10);
            }
        }

        function setHoverState(targetLi) {
            items.forEach(function (item) {
                item.classList.toggle("is-hovered", item === targetLi);
            });
            if (targetLi) {
                moveEffectTo(targetLi, false);
            } else if (activeIdx >= 0) {
                moveEffectTo(items[activeIdx], false);
            } else {
                filterEl.classList.remove("is-visible");
                textEl.classList.remove("is-visible");
            }
        }

        items.forEach(function (li, idx) {
            li.addEventListener("mouseenter", function () {
                setHoverState(li);
            });

            li.addEventListener("click", function () {
                activeIdx = idx;
                items.forEach(function (item, j) {
                    item.classList.toggle("active", j === idx);
                });
                moveEffectTo(li, true);
            });
        });

        container.addEventListener("mouseleave", function () {
            setHoverState(null);
        });

        window.addEventListener("resize", function () {
            if (activeIdx >= 0) moveEffectTo(items[activeIdx], false);
        }, { passive: true });

        if (activeIdx >= 0) {
            moveEffectTo(items[activeIdx], false);
        }
    }

    function initGooeyButtons() {
        var selector = ".ed-btn, .site-header .pill, .mc-blood-pill-link";
        document.addEventListener("pointermove", function (e) {
            var btn = e.target && e.target.closest ? e.target.closest(selector) : null;
            if (!btn) return;
            var r = btn.getBoundingClientRect();
            btn.style.setProperty("--gx", (e.clientX - r.left) + "px");
            btn.style.setProperty("--gy", (e.clientY - r.top) + "px");
        }, { passive: true });

        document.addEventListener("pointerenter", function (e) {
            if (reduceMotion) return;
            var btn = e.target && e.target.closest ? e.target.closest(selector) : null;
            if (!btn) return;
            var r = btn.getBoundingClientRect();
            var cx = e.clientX ? e.clientX - r.left : r.width / 2;
            var cy = e.clientY ? e.clientY - r.top : r.height / 2;
            btn.style.setProperty("--gx", cx + "px");
            btn.style.setProperty("--gy", cy + "px");

            for (var i = 0; i < 4; i++) {
                var spark = document.createElement("span");
                spark.className = "gooey-btn-spark";
                spark.style.left = cx + "px";
                spark.style.top = cy + "px";
                var angle = (Math.PI * 2 * i) / 4 + Math.random() * 0.8;
                var dist = 16 + Math.random() * 18;
                spark.style.setProperty("--bx", (Math.cos(angle) * dist).toFixed(1) + "px");
                spark.style.setProperty("--by", (Math.sin(angle) * dist).toFixed(1) + "px");
                btn.appendChild(spark);
                (function (el) {
                    setTimeout(function () {
                        if (el.parentNode) el.parentNode.removeChild(el);
                    }, 600);
                })(spark);
            }
        }, true);
    }

    document.addEventListener("DOMContentLoaded", function () {
        // Inject shared SVG gooey metaball filter once
        if (!document.getElementById("gooey-nav-filter")) {
            var svgNS = "http://www.w3.org/2000/svg";
            var svg = document.createElementNS(svgNS, "svg");
            svg.setAttribute("class", "gooey-svg-defs");
            svg.setAttribute("aria-hidden", "true");
            svg.innerHTML = '<defs><filter id="gooey-nav-filter"><feGaussianBlur in="SourceGraphic" stdDeviation="6" result="blur" /><feColorMatrix in="blur" mode="matrix" values="1 0 0 0 0  0 1 0 0 0  0 0 1 0 0  0 0 0 18 -7" result="gooey" /><feBlend in="SourceGraphic" in2="gooey" /></filter></defs>';
            document.body.insertBefore(svg, document.body.firstChild);
        }

        document.querySelectorAll(".gooey-nav-container").forEach(initGooeyNav);
        initGooeyButtons();
    });
})();
