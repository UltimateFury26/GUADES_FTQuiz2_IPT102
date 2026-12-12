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

    // Themed hover text for the bar charts and donuts (mouse, touch and keyboard focus).
    var tip = document.createElement("div");
    tip.className = "rp-tip";
    tip.setAttribute("role", "tooltip");
    tip.hidden = true;
    document.body.appendChild(tip);

    function place(text, x, y) {
        tip.textContent = text;
        tip.hidden = false;
        var half = tip.offsetWidth / 2;
        tip.style.left = Math.max(half + 8, Math.min(x, document.documentElement.clientWidth - half - 8)) + "px";
        tip.style.top = y + "px";
    }
    function textFor(el, e) {
        if (el.hasAttribute("data-tip")) { return el.getAttribute("data-tip"); }
        var a = el.getAttribute("data-a");
        var b = el.getAttribute("data-b");
        if (!e) { return a + "\n" + b; }
        var box = el.getBoundingClientRect();
        var dx = e.clientX - box.left - box.width / 2;
        var dy = e.clientY - box.top - box.height / 2;
        if (Math.sqrt(dx * dx + dy * dy) < box.width / 3) { return a + "\n" + b; }
        var turn = (Math.atan2(dx, -dy) / (2 * Math.PI) + 1) % 1;
        return turn * 100 < Number(el.getAttribute("data-p")) ? a : b;
    }
    function hide() { tip.hidden = true; }

    Array.prototype.forEach.call(document.querySelectorAll(".rp [data-tip], .rp [data-p]"), function (el) {
        el.addEventListener("pointermove", function (e) { place(textFor(el, e), e.clientX, e.clientY); });
        el.addEventListener("pointerleave", hide);
        el.addEventListener("focus", function () {
            var box = el.getBoundingClientRect();
            place(textFor(el), box.left + box.width / 2, box.top);
        });
        el.addEventListener("blur", hide);
    });
    window.addEventListener("scroll", hide, { passive: true });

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
