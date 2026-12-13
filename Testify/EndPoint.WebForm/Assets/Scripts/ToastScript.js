
(function (window, document) {
    const container = document.getElementById("toast-container");

    const toastTypes = {
        success: {
            title: "Success",
            icon: `
                <svg viewBox="0 0 24 24" fill="none"
                     stroke="currentColor" stroke-width="2.2"
                     stroke-linecap="round" stroke-linejoin="round">
                    <path d="M20 6 9 17l-5-5"/>
                </svg>
            `
        },

        error: {
            title: "Error",
            icon: `
                <svg viewBox="0 0 24 24" fill="none"
                     stroke="currentColor" stroke-width="2.2"
                     stroke-linecap="round" stroke-linejoin="round">
                    <circle cx="12" cy="12" r="9"/>
                    <path d="m15 9-6 6m0-6 6 6"/>
                </svg>
            `
        },

        info: {
            title: "Info",
            icon: `
                <svg viewBox="0 0 24 24" fill="none"
                     stroke="currentColor" stroke-width="2.2"
                     stroke-linecap="round" stroke-linejoin="round">
                    <circle cx="12" cy="12" r="9"/>
                    <path d="M12 11v5m0-8h.01"/>
                </svg>
            `
        }
    };

    function show(message, type, duration) {
        if (!container)
            return;

        const config = toastTypes[type];

        if (!config)
            return;

        const toast = document.createElement("div");
        toast.className = `toast toast-${type}`;

        toast.setAttribute(
            "role",
            type === "error" ? "alert" : "status"
        );

        // Icon
        const iconElement = document.createElement("div");
        iconElement.className = "toast-icon";
        iconElement.innerHTML = config.icon;

        // Content
        const contentElement = document.createElement("div");
        contentElement.className = "toast-content";

        const titleElement = document.createElement("div");
        titleElement.className = "toast-title";
        titleElement.textContent = config.title;

        const messageElement = document.createElement("div");
        messageElement.className = "toast-message";
        messageElement.textContent = message;

        contentElement.append(titleElement, messageElement);

        // Close button
        const closeButton = document.createElement("button");
        closeButton.className = "toast-close";
        closeButton.type = "button";
        closeButton.textContent = "×";
        closeButton.setAttribute("aria-label", "بستن پیام");

        // Progress bar
        const progressBar = document.createElement("div");
        progressBar.className = "toast-progress";

        if (duration > 0) {
            toast.style.setProperty(
                "--toast-duration",
                `${duration}ms`
            );

            toast.append(
                iconElement,
                contentElement,
                closeButton,
                progressBar
            );
        } else {
            toast.append(
                iconElement,
                contentElement,
                closeButton
            );
        }

        let removed = false;

        function removeToast() {
            if (removed)
                return;

            removed = true;

            toast.classList.add("toast-leaving");

            toast.addEventListener("animationend", function () {
                toast.remove();
            }, { once: true });
        }

        closeButton.addEventListener("click", removeToast);

        container.appendChild(toast);

        if (duration > 0)
            window.setTimeout(removeToast, duration);
    }

    window.Toast = {
        success: function (message, duration = 4000) {
            show(message, "success", duration);
        },

        error: function (message, duration = 4000) {
            show(message, "error", duration);
        },

        info: function (message, duration = 4000) {
            show(message, "info", duration);
        }
    };

})(window, document);
