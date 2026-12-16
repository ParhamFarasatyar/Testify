(function () {
    "use strict";

    var questionList = document.getElementById("questionList");
    var addButton = document.getElementById("btnAddQuestion");
    var hiddenQuestions = document.getElementById("hdnQuestions");
    var errorBox = document.getElementById("questionError");

    if (!questionList || !hiddenQuestions) {
        return;
    }

    function questionCards() {
        return questionList.querySelectorAll(".question-card");
    }

    function renumber() {
        var cards = questionCards();

        for (var i = 0; i < cards.length; i++) {
            cards[i].querySelector(".question-number").textContent = "Question " + (i + 1);

            var radios = cards[i].querySelectorAll('input[type="radio"]');
            for (var j = 0; j < radios.length; j++) {
                radios[j].name = "correctOption_" + i;
            }

            cards[i].querySelector(".remove-question").disabled = cards.length === 1;
        }
    }

    function createCard() {
        var card = document.createElement("div");
        card.className = "question-card";
        card.innerHTML =
            '<div class="question-header">' +
            '    <span class="question-number">Question</span>' +
            '    <button type="button" class="remove-question" title="Remove question" aria-label="Remove question">' +
            '        <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">' +
            '            <polyline points="3 6 5 6 21 6" />' +
            '            <path d="M19 6l-1 14H6L5 6" />' +
            '            <path d="M10 11v6" />' +
            '            <path d="M14 11v6" />' +
            '            <path d="M9 6V4h6v2" />' +
            '        </svg>' +
            '    </button>' +
            '</div>' +
            '<div class="form-grid">' +
            '    <div class="form-group">' +
            '        <label>Question Title</label>' +
            '        <input type="text" class="form-control" data-field="title" maxlength="100" placeholder="Short title" />' +
            '    </div>' +
            '    <div class="form-group">' +
            '        <label>Grade</label>' +
            '        <input type="number" class="form-control" data-field="grade" min="1" value="1" />' +
            '    </div>' +
            '</div>' +
            '<div class="form-group full-width">' +
            '    <label>Question Content</label>' +
            '    <textarea class="form-control" data-field="content" rows="3" placeholder="Write the question"></textarea>' +
            '</div>' +
            '<div class="option-list">' +
            '    <span class="option-title">Options</span>' +
            '    <label class="option-row"><input type="radio" aria-label="Mark option 1 as correct" /><input type="text" class="form-control" data-field="option" maxlength="150" placeholder="Option 1" /></label>' +
            '    <label class="option-row"><input type="radio" aria-label="Mark option 2 as correct" /><input type="text" class="form-control" data-field="option" maxlength="150" placeholder="Option 2" /></label>' +
            '    <label class="option-row"><input type="radio" aria-label="Mark option 3 as correct" /><input type="text" class="form-control" data-field="option" maxlength="150" placeholder="Option 3" /></label>' +
            '    <label class="option-row"><input type="radio" aria-label="Mark option 4 as correct" /><input type="text" class="form-control" data-field="option" maxlength="150" placeholder="Option 4" /></label>' +
            '</div>';

        return card;
    }

    function fillCard(card, question) {
        if (!question) {
            return;
        }

        if (question.Id) {
            card.setAttribute("data-id", question.Id);
        }

        var titleInput = card.querySelector('[data-field="title"]');
        var contentInput = card.querySelector('[data-field="content"]');
        var gradeInput = card.querySelector('[data-field="grade"]');
        var optionInputs = card.querySelectorAll('[data-field="option"]');
        var options = question.Options || [];

        titleInput.value = question.Title || "";
        contentInput.value = question.Content || "";

        if (question.Grade) {
            gradeInput.value = question.Grade;
        }

        for (var i = 0; i < optionInputs.length && i < options.length; i++) {
            var option = options[i] || {};
            var row = optionInputs[i].closest(".option-row");

            optionInputs[i].value = option.Content || "";

            if (option.Id) {
                row.setAttribute("data-option-id", option.Id);
            }

            row.querySelector('input[type="radio"]').checked = option.IsCorrect === true;
        }
    }

    function loadCards() {
        var questions = null;

        if (hiddenQuestions.value) {
            try {
                questions = JSON.parse(hiddenQuestions.value);
            } catch (e) {
                questions = null;
            }
        }

        if (questions && questions.length > 0) {
            for (var i = 0; i < questions.length; i++) {
                var card = createCard();
                fillCard(card, questions[i]);
                questionList.appendChild(card);
            }
        } else {
            questionList.appendChild(createCard());
        }

        renumber();
    }

    if (addButton) {
        addButton.addEventListener("click", function () {
            questionList.appendChild(createCard());
            renumber();
            if (errorBox) {
                errorBox.textContent = "";
            }
        });
    }

    questionList.addEventListener("click", function (event) {
        var removeButton = event.target.closest(".remove-question");

        if (!removeButton || removeButton.disabled) {
            return;
        }

        if (questionCards().length === 1) {
            return;
        }

        removeButton.closest(".question-card").remove();
        renumber();

        if (errorBox) {
            errorBox.textContent = "";
        }
    });

    function readCard(card) {
        var titleInput = card.querySelector('[data-field="title"]');
        var contentInput = card.querySelector('[data-field="content"]');
        var gradeInput = card.querySelector('[data-field="grade"]');
        var optionInputs = card.querySelectorAll('[data-field="option"]');

        var title = titleInput.value.trim();
        var content = contentInput.value.trim();
        var grade = parseInt(gradeInput.value, 10);

        if (!title) {
            return { error: "Title is required." };
        }

        if (!content) {
            return { error: "Content is required." };
        }

        if (!grade || grade < 1) {
            return { error: "Grade must be 1 or more." };
        }

        if (optionInputs.length !== 4) {
            return { error: "Exactly four options are required." };
        }

        var options = [];
        var correctCount = 0;

        for (var i = 0; i < optionInputs.length; i++) {
            var optionText = optionInputs[i].value.trim();

            if (!optionText) {
                return { error: "All four options are required." };
            }

            var row = optionInputs[i].closest(".option-row");
            var isCorrect = row.querySelector('input[type="radio"]').checked;

            if (isCorrect) {
                correctCount++;
            }

            var option = { Content: optionText, IsCorrect: isCorrect };
            var optionId = row.getAttribute("data-option-id");

            if (optionId) {
                option.Id = parseInt(optionId, 10);
            }

            options.push(option);
        }

        if (correctCount !== 1) {
            return { error: "Mark exactly one correct option." };
        }

        var question = {
            Title: title,
            Content: content,
            Grade: grade,
            Options: options
        };

        var questionId = card.getAttribute("data-id");

        if (questionId) {
            question.Id = parseInt(questionId, 10);
        }

        return { question: question };
    }

    window.validateExamJson = function () {
        if (typeof Page_ClientValidate === "function" && !Page_ClientValidate()) {
            return false;
        }

        if (errorBox) {
            errorBox.textContent = "";
        }

        var cards = questionCards();

        if (cards.length === 0) {
            if (errorBox) {
                errorBox.textContent = "Add at least one question.";
            }
            return false;
        }

        var questions = [];

        for (var i = 0; i < cards.length; i++) {
            var result = readCard(cards[i]);

            if (result.error) {
                if (errorBox) {
                    errorBox.textContent = "Question " + (i + 1) + ": " + result.error;
                }
                return false;
            }

            questions.push(result.question);
        }

        hiddenQuestions.value = JSON.stringify(questions);
        return true;
    };

    loadCards();
})();
