// ==========================================================================
// MediConnect GSAP & ScrollTrigger Editorial Animations
// Lightweight, accessible, respects prefers-reduced-motion.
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

    if (typeof ScrollTrigger !== "undefined") {
        gsap.registerPlugin(ScrollTrigger);
    }

    document.addEventListener("DOMContentLoaded", function () {
        // 1. Subtle Navbar Entrance
        const navItems = document.querySelectorAll(".mc-header .mc-brand, .mc-header .nav-item, .mc-header .mc-nav-actions > *");
        if (navItems.length) {
            gsap.from(navItems, {
                y: -10,
                opacity: 0,
                duration: 0.65,
                stagger: 0.04,
                ease: "power3.out",
                clearProps: "transform,opacity"
            });
        }

        // 2. Hero Editorial Word-by-Word Reveal
        const heroHeadings = document.querySelectorAll(".js-hero-words");
        if (heroHeadings.length) {
            const allInners = [];
            heroHeadings.forEach((heading) => {
                splitHeadingWords(heading);
                heading.querySelectorAll(".gsap-word-inner").forEach((el) => allInners.push(el));
            });
            if (allInners.length) {
                gsap.from(allInners, {
                    yPercent: 110,
                    opacity: 0,
                    duration: 0.9,
                    stagger: 0.08,
                    ease: "power3.out",
                    clearProps: "transform,opacity"
                });
            }
        }

        // 3. Hero Supporting Content Fade & Slide
        const heroFadeItems = document.querySelectorAll(".js-hero-fade");
        if (heroFadeItems.length) {
            gsap.from(heroFadeItems, {
                y: 22,
                opacity: 0,
                duration: 0.85,
                stagger: 0.1,
                delay: 0.25,
                ease: "power3.out",
                clearProps: "transform,opacity"
            });
        }

        // 4. Image Clip-Path Mask Reveals (Hero + Scroll Sections)
        document.querySelectorAll(".js-clip-reveal").forEach(function (el) {
            const isHero = el.closest(".ed-hero, .home-hero") !== null;
            const animConfig = {
                clipPath: "inset(0% 0% 0% 0%)",
                opacity: 1,
                duration: 1.05,
                ease: "power3.out",
                clearProps: "clipPath,opacity"
            };

            gsap.set(el, { clipPath: "inset(8% 0% 8% 0%)", opacity: 0 });

            if (isHero || typeof ScrollTrigger === "undefined") {
                gsap.to(el, { ...animConfig, delay: isHero ? 0.2 : 0 });
            } else {
                gsap.to(el, {
                    ...animConfig,
                    scrollTrigger: {
                        trigger: el,
                        start: "top 85%",
                        once: true
                    }
                });
            }
        });

        // 5. Scroll-Triggered Low-to-High Opacity Color & Content Reveal per Section
        if (typeof ScrollTrigger !== "undefined") {
            document.querySelectorAll(".js-color-band").forEach(function (band) {
                gsap.fromTo(
                    band,
                    { "--band-alpha": 0.1 },
                    {
                        "--band-alpha": 1,
                        ease: "none",
                        scrollTrigger: {
                            trigger: band,
                            start: "top 92%",
                            end: "top 32%",
                            scrub: true
                        }
                    }
                );

                const inner = band.querySelector(".container");
                if (inner) {
                    gsap.fromTo(
                        inner,
                        { opacity: 0.2 },
                        {
                            opacity: 1,
                            duration: 0.85,
                            ease: "power2.out",
                            clearProps: "opacity",
                            scrollTrigger: {
                                trigger: band,
                                start: "top 86%",
                                once: true
                            }
                        }
                    );
                }
            });

            // 6. Scroll-Triggered Fade-Up Elements
            document.querySelectorAll(".js-reveal-up").forEach(function (el) {
                gsap.from(el, {
                    y: 28,
                    opacity: 0,
                    duration: 0.8,
                    ease: "power2.out",
                    clearProps: "transform,opacity",
                    scrollTrigger: {
                        trigger: el,
                        start: "top 88%",
                        once: true
                    }
                });
            });

            // 6. Staggered Groups (Steps, Hospital Showcase, KPI Cells)
            document.querySelectorAll(".js-stagger-group").forEach(function (group) {
                const children = group.querySelectorAll(".js-stagger-item");
                if (!children.length) return;

                gsap.from(children, {
                    y: 24,
                    opacity: 0,
                    duration: 0.75,
                    stagger: 0.1,
                    ease: "power2.out",
                    clearProps: "transform,opacity",
                    scrollTrigger: {
                        trigger: group,
                        start: "top 86%",
                        once: true
                    }
                });
            });

            // 7. Subtle Decorative Parallax Images
            document.querySelectorAll(".js-parallax-subtle").forEach(function (el) {
                gsap.to(el, {
                    y: -22,
                    ease: "none",
                    scrollTrigger: {
                        trigger: el,
                        start: "top bottom",
                        end: "bottom top",
                        scrub: 0.8
                    }
                });
            });

            // 8. Footer Reveal
            const footer = document.querySelector(".mc-footer");
            if (footer) {
                gsap.from(footer.querySelectorAll(".js-footer-col"), {
                    y: 20,
                    opacity: 0,
                    duration: 0.7,
                    stagger: 0.08,
                    ease: "power2.out",
                    clearProps: "transform,opacity",
                    scrollTrigger: {
                        trigger: footer,
                        start: "top 92%",
                        once: true
                    }
                });
            }
        }
    });

    // Helper: wrap text nodes cleanly while keeping <em> / <br> intact
    function splitHeadingWords(container) {
        const walk = (node) => {
            const childNodes = Array.from(node.childNodes);
            childNodes.forEach((child) => {
                if (child.nodeType === Node.TEXT_NODE) {
                    const text = child.textContent;
                    if (!text || !text.trim()) return;

                    const frag = document.createDocumentFragment();
                    const parts = text.split(/(\s+)/);
                    parts.forEach((part) => {
                        if (/^\s+$/.test(part)) {
                            frag.appendChild(document.createTextNode(part));
                        } else if (part.length > 0) {
                            const mask = document.createElement("span");
                            mask.className = "gsap-word-mask";
                            const inner = document.createElement("span");
                            inner.className = "gsap-word-inner";
                            inner.textContent = part;
                            mask.appendChild(inner);
                            frag.appendChild(mask);
                        }
                    });
                    node.replaceChild(frag, child);
                } else if (child.nodeType === Node.ELEMENT_NODE && child.tagName !== "BR") {
                    walk(child);
                }
            });
        };
        walk(container);
    }
})();
