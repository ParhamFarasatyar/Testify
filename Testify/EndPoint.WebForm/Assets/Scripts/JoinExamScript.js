(function () {
    "use strict";

    var joinModal = document.getElementById("joinExamModal");
    var previewModal = document.getElementById("examPreviewModal");
    var tokenInput = document.getElementById("joinExamToken");
    var errorMessage = document.getElementById("joinExamError");

    // Front-end preview data. Replace it with the exam data from the server later.
    var previewExam = {
        title: "Introduction to C#",
        instructor: "Sara Ahmadi",
        difficulty: "Beginner",
        duration: "30 min",
        totalScore: "100",
        description: "This exam checks your basic C# knowledge. Good luck!"
    };

    function openModal(modal) {
        if (modal) {
            modal.classList.add("active");
        }
    }

    function closeModal(modal) {
        if (modal) {
            modal.classList.remove("active");
        }
    }

    function setError(message) {
        if (errorMessage) {
            errorMessage.textContent = message || "";
        }
    }

    // Front-end check only. The server must check the token later.
    function findExamByToken(token) {
        // Tokens are made in the Exam entity as "exam_" + a GUID.
        var tokenPattern = /^exam_[a-z0-9-]{6,}$/i;

        if (!tokenPattern.test(token)) {
            return null;
        }

        return previewExam;
    }

    function showExamPreview(exam) {
        document.getElementById("examPreviewTitle").textContent = exam.title;
        document.getElementById("examPreviewInstructor").textContent = exam.instructor;
        document.getElementById("examPreviewDifficulty").textContent = exam.difficulty;
        document.getElementById("examPreviewDuration").textContent = exam.duration;
        document.getElementById("examPreviewTotalScore").textContent = exam.totalScore;
        document.getElementById("examPreviewDescription").textContent = exam.description;

        closeModal(joinModal);
        openModal(previewModal);
    }

    window.openJoinExamModal = function () {
        if (!joinModal) {
            return false;
        }

        if (tokenInput) {
            tokenInput.value = "";
        }

        setError("");
        openModal(joinModal);

        if (tokenInput) {
            tokenInput.focus();
        }

        return false;
    };

    function submitToken() {
        var token = tokenInput ? tokenInput.value.trim() : "";

        if (!token) {
            setError("Please enter the exam token.");
            return;
        }

        var exam = findExamByToken(token);

        if (!exam) {
            setError("This token is not valid. Check the token and try again.");
            return;
        }

        setError("");
        showExamPreview(exam);
    }

    var submitButton = document.getElementById("btnSubmitJoinExam");

    if (submitButton) {
        submitButton.addEventListener("click", submitToken);
    }

    if (tokenInput) {
        tokenInput.addEventListener("keydown", function (event) {
            if (event.key === "Enter") {
                event.preventDefault();
                submitToken();
            }
        });

        tokenInput.addEventListener("input", function () {
            setError("");
        });
    }

    var closeTargets = document.querySelectorAll("[data-close-modal]");

    Array.prototype.forEach.call(closeTargets, function (button) {
        button.addEventListener("click", function () {
            closeModal(document.getElementById(button.getAttribute("data-close-modal")));
        });
    });

    [joinModal, previewModal].forEach(function (modal) {
        if (!modal) {
            return;
        }

        modal.addEventListener("click", function (event) {
            if (event.target === modal) {
                closeModal(modal);
            }
        });
    });

    document.addEventListener("keydown", function (event) {
        if (event.key !== "Escape") {
            return;
        }

        if (previewModal && previewModal.classList.contains("active")) {
            closeModal(previewModal);
            return;
        }

        if (joinModal && joinModal.classList.contains("active")) {
            closeModal(joinModal);
        }
    });
})();
