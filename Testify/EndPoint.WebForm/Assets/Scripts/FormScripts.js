(function () {
    "use strict";

    window.togglePassword = function (button) {
        var wrapper = button.closest(".password-field");
        if (!wrapper) {
            return;
        }

        var input = wrapper.querySelector("input");
        if (!input) {
            return;
        }

        var isPassword = input.type === "password";

        input.type = isPassword ? "text" : "password";
        button.classList.toggle("show-password", isPassword);
        button.setAttribute("aria-label", isPassword ? "Hide password" : "Show password");
    };
})();
