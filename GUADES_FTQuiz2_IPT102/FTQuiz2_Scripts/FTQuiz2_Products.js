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
