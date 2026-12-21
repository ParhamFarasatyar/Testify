(function () {
    "use strict";

    var questionContainer = document.getElementById("questionContainer");
    var questions = questionContainer ? questionContainer.querySelectorAll(".attempt-question") : [];
    var counter = document.getElementById("questionCounter");
    var progressFill = document.getElementById("questionProgress");
    var nextButton = document.getElementById("btnNextQuestion");
    var emptyState = document.getElementById("examEmptyState");
    var timerValue = document.getElementById("lblExamTimer");
    var timerBox = document.getElementById("examTimerBox");
    var timeLimitField = document.getElementById("hdnExamTimeLimit");
    var answersField = document.getElementById("hdnAnswers");
    var ratingField = document.getElementById("hdnExamRating");
    var finishButton = document.getElementById("btnFinishExam");
    var resultModal = document.getElementById("pnlResultModal");
    var starRating = document.getElementById("starRating");

    var currentIndex = 0;
    var submitted = false;

    // Rating stars work on the result modal only.
    function paintStars(value) {
        if (!starRating) {
            return;
        }

        var stars = starRating.querySelectorAll(".star-button");

        for (var i = 0; i < stars.length; i++) {
            var starValue = parseInt(stars[i].getAttribute("data-value"), 10);
            stars[i].classList.toggle("active", starValue <= value);
            stars[i].setAttribute("aria-checked", starValue === value ? "true" : "false");
        }
    }

    if (starRating) {
        var starButtons = starRating.querySelectorAll(".star-button");

        for (var s = 0; s < starButtons.length; s++) {
            starButtons[s].addEventListener("click", function () {
                var value = parseInt(this.getAttribute("data-value"), 10);

                if (ratingField) {
                    ratingField.value = value;
                }

                paintStars(value);
            });
        }

        var savedRating = ratingField ? parseInt(ratingField.value, 10) : 0;

        if (!isNaN(savedRating) && savedRating > 0) {
            paintStars(savedRating);
        }
    }

    // After the exam ends, the server opens the result modal. Do not start the timer again.
    if (resultModal && resultModal.classList.contains("active")) {
        return;
    }

    if (!nextButton || !questionContainer) {
        return;
    }

    for (var q = 0; q < questions.length; q++) {
        var radios = questions[q].querySelectorAll('input[type="radio"]');

        for (var r = 0; r < radios.length; r++) {
            radios[r].name = "question_" + q;
        }
    }

    function showQuestion(index) {
        currentIndex = index;

        for (var i = 0; i < questions.length; i++) {
            questions[i].classList.toggle("current", i === currentIndex);
        }

        if (counter) {
            counter.textContent = "Question " + (currentIndex + 1) + " of " + questions.length;
        }

        if (progressFill) {
            progressFill.style.width = (((currentIndex + 1) / questions.length) * 100) + "%";
        }

        nextButton.textContent = currentIndex === questions.length - 1 ? "Finish Exam" : "Next";
    }

    function collectAnswers() {
        var answers = [];

        for (var i = 0; i < questions.length; i++) {
            var questionId = parseInt(questions[i].getAttribute("data-question-id"), 10);
            var checked = questions[i].querySelector('input[type="radio"]:checked');

            answers.push({
                QuestionId: questionId,
                OptionId: checked ? parseInt(checked.value, 10) : null
            });
        }

        return answers;
    }

    function submitExam() {
        if (submitted || !finishButton) {
            return;
        }

        submitted = true;
        nextButton.disabled = true;

        if (answersField) {
            answersField.value = JSON.stringify(collectAnswers());
        }

        finishButton.click();
    }

    var timerId = null;
    var secondsLeft = 0;

    function renderTimer() {
        var minutes = Math.floor(secondsLeft / 60);
        var seconds = secondsLeft % 60;

        if (timerValue) {
            timerValue.textContent =
                (minutes < 10 ? "0" : "") + minutes + ":" +
                (seconds < 10 ? "0" : "") + seconds;
        }

        if (timerBox) {
            timerBox.classList.toggle("warning", secondsLeft <= 60);
        }
    }

    function startTimer() {
        var minutes = timeLimitField ? parseInt(timeLimitField.value, 10) : 0;

        if (isNaN(minutes) || minutes <= 0) {
            return;
        }

        secondsLeft = minutes * 60;
        renderTimer();

        timerId = window.setInterval(function () {
            secondsLeft--;

            if (secondsLeft <= 0) {
                secondsLeft = 0;
                renderTimer();
                window.clearInterval(timerId);
                timerId = null;
                submitExam();
                return;
            }

            renderTimer();
        }, 1000);
    }

    if (questions.length === 0) {
        nextButton.style.display = "none";

        if (emptyState) {
            emptyState.classList.add("visible");
        }

        return;
    }

    if (emptyState) {
        emptyState.classList.remove("visible");
    }

    showQuestion(0);
    startTimer();

    nextButton.addEventListener("click", function () {
        if (submitted) {
            return;
        }

        if (currentIndex < questions.length - 1) {
            showQuestion(currentIndex + 1);
            return;
        }

        submitExam();
    });
})();
