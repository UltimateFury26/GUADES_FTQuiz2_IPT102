// Manage Content: live preview, character counters, save-bar status and image drop zones.
(function () {
    "use strict";
    var form = document.querySelector("[data-mc-form]");
    if (!form) { return; }
    var all = function (s) { return Array.prototype.slice.call(form.querySelectorAll(s)); };
    var fields = all("input.form-input, textarea.form-input");
    var files = all(".mc-file");
    var status = form.querySelector("[data-mc-status]");
    var submitting = false, dirty = false;

    function refresh() {
        all("[data-mc-bind]").forEach(function (el) {
            var input = document.getElementById(el.getAttribute("data-mc-bind"));
            var value = input ? input.value.trim() : "";
            el.textContent = value || el.getAttribute("data-empty") || "";
            var row = el.closest("[data-mc-row]");
            if (row) { row.hidden = !value; }
        });
        fields.forEach(function (f) {
            if (!f.mcCount) { return; }
            f.mcCount.textContent = f.value.length + " / " + f.maxLength;
            f.mcCount.classList.toggle("near", f.value.length > f.maxLength * 0.9);
        });
        var bar = form.querySelector("[data-mc-meter]");
        if (bar) {
            var done = fields.filter(function (f) { return f.value.trim(); }).length;
            bar.style.width = (done / fields.length * 100) + "%";
            form.querySelector("[data-mc-meter-text]").textContent = done + " of " + fields.length + " fields filled";
        }
    }

    function mark() {
        dirty = fields.some(function (f) { return f.value !== f.defaultValue; }) ||
                files.some(function (f) { return f.files.length > 0; }) ||
                all('input[type="checkbox"]').some(function (c) { return c.checked !== c.defaultChecked; }) ||
                all('input[type="color"]').some(function (c) { return c.value !== c.defaultValue; });
        if (status) {
            status.textContent = dirty ? "You have unsaved changes" : "No changes yet";
            status.classList.toggle("dirty", dirty);
        }
    }

    fields.forEach(function (f) {
        if (f.tagName === "TEXTAREA" && f.maxLength > 0) {
            f.mcCount = document.createElement("small");
            f.mcCount.className = "mc-count";
            f.parentNode.insertBefore(f.mcCount, f.nextSibling);
        }
    });

    files.forEach(function (input) {
        var zone = input.closest("[data-mc-drop]");
        var label = zone.querySelector(".mc-drop");
        var name = zone.querySelector("[data-mc-name]");
        var img = zone.querySelector('[data-mc-img="' + input.id + '"]');
        var state = zone.querySelector("[data-mc-state]");
        var empty = zone.querySelector("[data-mc-empty]");
        var old = { src: img.getAttribute("src"), hidden: img.hidden, name: name.textContent, state: state && state.textContent };

        var mirrors = all('[data-mc-mirror="' + input.id + '"]');
        function mirror() {
            mirrors.forEach(function (m) { m.setAttribute("src", img.getAttribute("src") || ""); m.hidden = img.hidden; });
        }
        function restore() {
            img.setAttribute("src", old.src || "");
            img.hidden = old.hidden;
            name.textContent = old.name;
            if (state) { state.textContent = old.state; }
            if (empty) { empty.hidden = false; }
            label.classList.remove("bad");
            mirror();
        }
        function show() {
            var file = input.files[0];
            restore();
            if (!file) { return; }
            if (!/\.(jpe?g|png|gif)$/i.test(file.name) || file.size > 5 * 1024 * 1024) {
                input.value = "";
                name.textContent = "Choose a JPG, PNG or GIF up to 5 MB";
                label.classList.add("bad");
                return;
            }
            var reader = new FileReader();
            reader.onload = function () { img.src = reader.result; img.hidden = false; mirror(); };
            reader.readAsDataURL(file);
            name.textContent = file.name;
            if (state) { state.textContent = "New, not saved yet"; }
            if (empty) { empty.hidden = true; }
        }
        input.mcRestore = restore;
        input.addEventListener("change", function () { show(); mark(); });
        ["dragenter", "dragover"].forEach(function (t) {
            zone.addEventListener(t, function (e) { e.preventDefault(); zone.classList.add("over"); });
        });
        zone.addEventListener("dragleave", function (e) {
            if (!zone.contains(e.relatedTarget)) { zone.classList.remove("over"); }
        });
        zone.addEventListener("drop", function (e) {
            e.preventDefault();
            zone.classList.remove("over");
            if (e.dataTransfer.files.length) { input.files = e.dataTransfer.files; show(); mark(); }
        });
    });

    form.addEventListener("input", function () { refresh(); mark(); });
    form.addEventListener("change", mark);
    form.addEventListener("reset", function () {
        setTimeout(function () { files.forEach(function (f) { f.mcRestore(); }); refresh(); mark(); }, 0);
    });
    form.addEventListener("submit", function (e) {
        // Web.config accepts 10 MB per request; stop here instead of showing a server error page.
        var total = files.reduce(function (sum, f) { return sum + (f.files[0] ? f.files[0].size : 0); }, 0);
        if (total > 9.5 * 1024 * 1024) {
            e.preventDefault();
            e.stopImmediatePropagation();
            status.textContent = "These images are over 10 MB together. Save a few at a time.";
            status.classList.add("dirty");
            return;
        }
        setTimeout(function () { submitting = !e.defaultPrevented; }, 0);
        submitting = true;
    });
    window.addEventListener("beforeunload", function (e) {
        if (dirty && !submitting) { e.preventDefault(); e.returnValue = ""; }
    });
    refresh();
})();
