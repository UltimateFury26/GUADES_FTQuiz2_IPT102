/* FTQuiz2_Posts.js - Manage Posts: status tabs, search, live preview and character counters. */
(function () {
    "use strict";

    var tabs = document.querySelector("[data-mp-tabs]");
    var search = document.querySelector("[data-mp-search]");
    var cards = document.querySelectorAll("[data-mp-state]");

    if (tabs && search) {
        var filter = "all";
        var glider = tabs.querySelector(".mp-tabs__glider");
        var none = document.querySelector("[data-mp-none]");

        var slide = function () {
            var on = tabs.querySelector('[aria-pressed="true"]');
            glider.style.width = on.offsetWidth + "px";
            glider.style.transform = "translateX(" + on.offsetLeft + "px)";
        };
        var apply = function () {
            var term = search.value.trim().toLowerCase();
            var shown = 0;
            Array.prototype.forEach.call(cards, function (card) {
                var match = (filter === "all" || card.getAttribute("data-mp-state") === filter)
                    && card.getAttribute("data-mp-text").toLowerCase().indexOf(term) !== -1;
                card.hidden = !match;
                if (match) { shown++; }
            });
            none.hidden = shown > 0;
        };

        tabs.hidden = search.hidden = false;
        tabs.addEventListener("click", function (e) {
            var button = e.target.closest("[data-mp-filter]");
            if (!button) { return; }
            Array.prototype.forEach.call(tabs.querySelectorAll("button"), function (b) {
                b.setAttribute("aria-pressed", String(b === button));
            });
            filter = button.getAttribute("data-mp-filter");
            slide();
            apply();
        });
        search.addEventListener("input", apply);
        window.addEventListener("resize", slide);
        slide();
        // The display font can load late and change the tab widths.
        if (document.fonts) { document.fonts.ready.then(slide); }
    }

    Array.prototype.forEach.call(document.querySelectorAll("[data-mp-input]"), function (input) {
        var name = input.getAttribute("data-mp-input");
        var preview = document.querySelector('[data-mp-preview="' + name + '"]');
        var counter = document.querySelector('[data-mp-counter="' + name + '"]');
        var update = function () {
            if (preview) { preview.textContent = input.value || preview.getAttribute("data-empty"); }
            if (counter) { counter.textContent = input.value.length + " / " + input.maxLength; }
        };
        input.addEventListener("input", update);
        update();
    });
})();
