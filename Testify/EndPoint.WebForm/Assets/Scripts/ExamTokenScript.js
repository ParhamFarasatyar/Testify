(function () {
    "use strict";

    var modal = document.getElementById("examTokenModal");
    var tokenField = document.getElementById("hdnExamToken");
    var tokenValue = document.getElementById("examTokenValue");
    var modalCopyButton = document.getElementById("btnCopyExamToken");
    var closeButton = document.getElementById("btnCloseExamTokenModal");

    function copyToClipboard(text) {
        if (navigator.clipboard && window.isSecureContext) {
            return navigator.clipboard.writeText(text);
        }

        return new Promise(function (resolve, reject) {
            var area = document.createElement("textarea");
            area.value = text;
            area.setAttribute("readonly", "");
            area.style.position = "fixed";
            area.style.opacity = "0";
            document.body.appendChild(area);
            area.select();

            try {
                if (document.execCommand("copy")) {
                    resolve();
                } else {
                    reject();
                }
            } catch (e) {
                reject(e);
            }

            document.body.removeChild(area);
        });
    }

    function markCopied(button) {
        if (!button.hasAttribute("data-original-label")) {
            button.setAttribute("data-original-label", button.textContent);
        }

        button.textContent = "Copied!";
        button.classList.add("copied");

        window.setTimeout(function () {
            button.textContent = button.getAttribute("data-original-label");
            button.classList.remove("copied");
        }, 1500);
    }

    document.addEventListener("click", function (event) {
        var button = event.target.closest("[data-copy-token]");

        if (!button) {
            return;
        }

        var token = button.getAttribute("data-copy-token");

        if (!token) {
            return;
        }

        copyToClipboard(token).then(function () {
            markCopied(button);
        }, function () {});
    });

    if (modal && tokenField && tokenField.value) {
        if (tokenValue) {
            tokenValue.textContent = tokenField.value;
        }

        if (modalCopyButton) {
            modalCopyButton.setAttribute("data-copy-token", tokenField.value);
        }

        modal.classList.add("active");
    }

    if (modal && closeButton) {
        closeButton.addEventListener("click", function () {
            var url = modal.getAttribute("data-redirect-url");

            if (url) {
                window.location.href = url;
            }
        });
    }
})();
