(function () {
    "use strict";

    var overlay = null;

    function getOverlay() {
        if (overlay) {
            return overlay;
        }
        overlay = document.getElementById("pageLoader");
        return overlay;
    }

    function show() {
        var el = getOverlay();
        if (!el) {
            return;
        }
        el.classList.add("is-visible");
        el.setAttribute("aria-hidden", "false");
        document.body.classList.add("page-loader-lock");
    }

    function hide() {
        var el = getOverlay();
        if (!el) {
            return;
        }
        el.classList.remove("is-visible");
        el.setAttribute("aria-hidden", "true");
        document.body.classList.remove("page-loader-lock");
    }

    function formIsValid(form) {
        if (typeof Page_ClientValidate === "function") {
            if (!Page_ClientValidate()) {
                return false;
            }
        }
        if (typeof form.checkValidity === "function") {
            if (!form.checkValidity()) {
                return false;
            }
        }
        return true;
    }

    function onDomReady() {
        document.addEventListener("submit", function (e) {
            var form = e.target;
            if (!form || !form.hasAttribute("data-loading")) {
                return;
            }

            if (!formIsValid(form)) {
                return;
            }

            show();

            var buttons = form.querySelectorAll("[data-loading-disable]");
            window.setTimeout(function () {
                for (var i = 0; i < buttons.length; i++) {
                    buttons[i].disabled = true;
                }
            }, 0);
        });

        if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                hide();
            });
        }

        window.addEventListener("pageshow", function (e) {
            if (e.persisted) {
                hide();
            }
        });
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", onDomReady);
    } else {
        onDomReady();
    }
})();