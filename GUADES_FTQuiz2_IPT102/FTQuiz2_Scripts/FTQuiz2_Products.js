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

/* Product details page: the Size switch (320 ML / 500 ML) swaps the big bottle picture,
   and the Flavor picker scrolls so the current flavour is in view. */
(function () {
    "use strict";

    function ready(fn) {
        if (document.readyState !== "loading") { fn(); }
        else { document.addEventListener("DOMContentLoaded", fn); }
    }

    ready(function () {
        var sizes = document.querySelector("[data-pd-sizes]");
        var image = document.querySelector("[data-pd-main-image]");

        if (sizes) {
            var buttons = Array.prototype.slice.call(sizes.querySelectorAll("[data-size]"));

            buttons.forEach(function (button) {
                button.addEventListener("click", function () {
                    var size = button.getAttribute("data-size");

                    buttons.forEach(function (b) {
                        var on = b === button;
                        b.classList.toggle("is-active", on);
                        b.setAttribute("aria-checked", on ? "true" : "false");
                    });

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
            });
        }

        var strip = document.querySelector("[data-pd-flavors]");
        var current = strip && strip.querySelector(".is-current");
        if (strip && current) {
            strip.scrollLeft = Math.max(0, current.offsetLeft - strip.offsetLeft - 8);
        }
    });
})();
