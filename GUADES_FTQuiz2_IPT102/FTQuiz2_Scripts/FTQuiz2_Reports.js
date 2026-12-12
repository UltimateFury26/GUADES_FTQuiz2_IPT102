/* FTQuiz2_Reports.js - topic tabs and count-up numbers. Without JavaScript every topic is shown. */
(function () {
    "use strict";

    var links = Array.prototype.slice.call(document.querySelectorAll(".rp-tabs a"));
    var views = Array.prototype.slice.call(document.querySelectorAll(".rp-view"));

    function show(id) {
        if (!views.some(function (v) { return v.id === id; })) { id = "accounts"; }
        views.forEach(function (v) { v.hidden = v.id !== id; });
        links.forEach(function (a) { a.setAttribute("aria-current", String(a.hash === "#" + id)); });
    }

    links.forEach(function (a) {
        a.addEventListener("click", function (e) {
            e.preventDefault();
            history.replaceState(null, "", a.hash);
            show(a.hash.slice(1));
        });
    });
    window.addEventListener("hashchange", function () { show(location.hash.slice(1)); });
    show(location.hash.slice(1));

    if (window.matchMedia("(prefers-reduced-motion: reduce)").matches) { return; }
    Array.prototype.forEach.call(document.querySelectorAll("[data-rp-count]"), function (el) {
        var end = parseInt(el.textContent, 10);
        var start = null;
        if (!end) { return; }
        requestAnimationFrame(function step(time) {
            start = start === null ? time : start;
            var t = Math.min((time - start) / 700, 1);
            el.textContent = Math.round(end * t);
            if (t < 1) { requestAnimationFrame(step); }
        });
    });
})();
