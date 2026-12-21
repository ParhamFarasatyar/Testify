(function () {
    "use strict";

    var joinModal = document.getElementById("pnlJoinExam");
    var tokenInput = document.getElementById("txtJoinExamToken");
    var errorMessage = document.getElementById("lblJoinExamError");
    var continueButton = document.getElementById("btnContinueJoinExam");

    function setError(message) {
        if (errorMessage) {
            errorMessage.textContent = message || "";
        }
    }

    window.openJoinExamModal = function () {
        if (!joinModal) {
            return false;
        }

        if (tokenInput) {
            tokenInput.value = "";
        }

        setError("");
        joinModal.classList.add("active");

        if (tokenInput) {
            tokenInput.focus();
        }

        return false;
    };

    if (tokenInput) {
        tokenInput.addEventListener("keydown", function (event) {
            if (event.key === "Enter") {
                event.preventDefault();

                if (continueButton) {
                    continueButton.click();
                }
            }
        });

        tokenInput.addEventListener("input", function () {
            setError("");
        });
    }
})();
