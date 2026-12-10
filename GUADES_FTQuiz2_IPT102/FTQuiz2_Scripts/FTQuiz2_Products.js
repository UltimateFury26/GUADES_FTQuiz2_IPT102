/* FTQuiz2_Products.js - touch behaviour for the Products page cards.
   On a mouse the cards open with CSS :hover and on the keyboard with :focus-within, so no script is needed.
   Touch screens have no hover: the first tap opens a card (shows the wavy panel), a second tap on the card or its
   button goes to the details page. Tapping elsewhere closes it. */
(function () {
    "use strict";

    function ready(fn) {
        if (document.readyState !== "loading") { fn(); }
        else { document.addEventListener("DOMContentLoaded", fn); }
    }

    ready(function () {
        var grid = document.querySelector("[data-mg-product-grid]");
        if (!grid) { return; }

        var cards = Array.prototype.slice.call(grid.querySelectorAll("[data-pcard]"));
        var noHover = window.matchMedia && window.matchMedia("(hover: none)").matches;

        function closeAll(except) {
            cards.forEach(function (card) { if (card !== except) { card.classList.remove("is-open"); } });
        }

        if (noHover) {
            cards.forEach(function (card) {
                var visual = card.querySelector(".mm-pcard__visual");
                if (!visual) { return; }
                visual.addEventListener("click", function (e) {
                    if (!card.classList.contains("is-open")) {
                        e.preventDefault();
                        closeAll(card);
                        card.classList.add("is-open");
                    }
                });
            });
            document.addEventListener("click", function (e) {
                if (!e.target.closest("[data-pcard]")) { closeAll(null); }
            });
        }

        document.addEventListener("keydown", function (e) {
            if (e.key === "Escape") { closeAll(null); }
        });
    });
})();

/* Product details page.
   - Size switch (320 ML / 500 ML) swaps the big bottle picture.
   - Flavor picker: clicking another flavour does NOT reload the page. The script fetches that product's details page,
     then swaps only the parts that change (gallery, title/description, size + checkout, panel colours, breadcrumb and
     tab title). The flavour strip itself is never replaced, so it keeps its scroll position. The address bar is updated
     with history.pushState and the Back / Forward buttons work. If anything goes wrong the link simply opens normally. */
(function () {
    "use strict";

    function ready(fn) {
        if (document.readyState !== "loading") { fn(); }
        else { document.addEventListener("DOMContentLoaded", fn); }
    }

    ready(function () {
        var root = document.querySelector(".mm-pd");
        if (!root) { return; }

        var strip = root.querySelector("[data-pd-flavors]");
        var cache = {};              // url -> parsed document, so going back to a flavour is instant
        var ticket = 0;              // only the latest click is allowed to update the page

        /* ---------- Size switch (delegated, because the buttons are swapped with the flavour) ---------- */
        root.addEventListener("click", function (e) {
            var button = e.target.closest ? e.target.closest("[data-pd-sizes] [data-size]") : null;
            if (!button) { return; }

            var group = button.parentNode;
            var size = button.getAttribute("data-size");
            Array.prototype.forEach.call(group.querySelectorAll("[data-size]"), function (b) {
                var on = b === button;
                b.classList.toggle("is-active", on);
                b.setAttribute("aria-checked", on ? "true" : "false");
            });

            var image = root.querySelector("[data-pd-main-image]");
            if (!image) { return; }
            var next = image.getAttribute("data-src-" + size);
            var alt = image.getAttribute("data-alt-" + size);
            if (!next) { return; }
            if (alt) { image.setAttribute("alt", alt); }
            if (image.getAttribute("src") === next) { return; }

            image.classList.add("is-swapping");
            var preload = new Image();
            preload.onload = preload.onerror = function () {
                image.setAttribute("src", next);
                image.classList.remove("is-swapping");
            };
            preload.src = next;
        });

        /* ---------- Flavor strip ---------- */
        function showCurrentFlavor(smooth) {
            var current = strip && strip.querySelector(".is-current");
            if (!current) { return; }
            var left = current.offsetLeft - strip.offsetLeft;
            var right = left + current.offsetWidth;
            if (left >= strip.scrollLeft + 8 && right <= strip.scrollLeft + strip.clientWidth - 8) { return; }   // already in view
            var target = Math.max(0, left - (strip.clientWidth - current.offsetWidth) / 2);
            if (smooth && strip.scrollTo) { strip.scrollTo({ left: target, behavior: "smooth" }); }
            else { strip.scrollLeft = target; }
        }
        showCurrentFlavor(false);

        function markCurrent(url) {
            var path = new URL(url, location.href).pathname;
            Array.prototype.forEach.call(strip.querySelectorAll("[data-pd-flavor]"), function (a) {
                var on = new URL(a.href, location.href).pathname === path;
                var name = a.getAttribute("title") || "";
                a.classList.toggle("is-current", on);
                if (on) { a.setAttribute("aria-current", "page"); }
                else { a.removeAttribute("aria-current"); }
                a.setAttribute("aria-label", (on ? "Current flavor: " : "View ") + name);
            });
        }

        /* ---------- Loading the next flavour ---------- */
        function fetchPage(url) {
            if (cache[url]) { return Promise.resolve(cache[url]); }
            return fetch(url, { credentials: "same-origin", headers: { "X-Requested-With": "XMLHttpRequest" } })
                .then(function (res) {
                    if (!res.ok) { throw new Error("status " + res.status); }
                    return res.text();
                })
                .then(function (html) {
                    var doc = new DOMParser().parseFromString(html, "text/html");
                    if (!doc.querySelector(".mm-pd [data-pd-swap='gallery']")) { throw new Error("not a details page"); }
                    cache[url] = doc;
                    return doc;
                });
        }

        function preloadMain(doc) {
            return new Promise(function (resolve) {
                var img = doc.querySelector("[data-pd-main-image]");
                if (!img) { resolve(); return; }
                var probe = new Image();
                var done = function () { resolve(); };
                probe.onload = probe.onerror = done;
                setTimeout(done, 1500);          // never keep the person waiting on a slow picture
                probe.src = img.getAttribute("src");
            });
        }

        function swapPart(name, doc) {
            var from = doc.querySelector(".mm-pd [data-pd-swap='" + name + "']");
            var to = root.querySelector("[data-pd-swap='" + name + "']");
            if (from && to) { to.innerHTML = from.innerHTML; }
        }

        function apply(doc, url) {
            var fresh = doc.querySelector(".mm-pd");
            var style = fresh.getAttribute("style");
            if (style) { root.setAttribute("style", style); }            // --pd-main / --pd-deep panel colours

            swapPart("gallery", doc);
            swapPart("head", doc);
            swapPart("buy", doc);

            var crumb = doc.querySelector("[data-pd-crumb]");
            var crumbNow = root.querySelector("[data-pd-crumb]");
            if (crumb && crumbNow) { crumbNow.textContent = crumb.textContent; }

            if (doc.title) { document.title = doc.title; }
            markCurrent(url);
            showCurrentFlavor(true);
        }

        function go(url, push) {
            var mine = ++ticket;
            root.classList.add("is-loading");

            return fetchPage(url).then(function (doc) {
                return preloadMain(doc).then(function () { return doc; });
            }).then(function (doc) {
                if (mine !== ticket) { return; }                          // a newer click took over
                apply(doc, url);
                if (push) { history.pushState({ pdFlavor: true }, "", url); }
                root.classList.remove("is-loading");
            }).catch(function () {
                if (mine !== ticket) { return; }
                location.href = url;                                      // fall back to a normal page load
            });
        }

        if (!strip || !window.fetch || !window.DOMParser || !window.history || !history.pushState) { return; }

        history.replaceState({ pdFlavor: true }, "", location.href);

        strip.addEventListener("click", function (e) {
            var link = e.target.closest ? e.target.closest("[data-pd-flavor]") : null;
            if (!link) { return; }
            if (e.defaultPrevented || e.button !== 0 || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) { return; }   // new-tab clicks keep working
            e.preventDefault();
            if (link.classList.contains("is-current")) { return; }
            go(link.href, true);
        });

        window.addEventListener("popstate", function (e) {
            if (e.state && e.state.pdFlavor) { go(location.href, false); }
        });
    });
})();
