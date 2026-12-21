<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="AttemptExam.aspx.cs" Inherits="EndPoint.WebForm.AttemptExam" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/AttemptExamStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    Testify - Attempt Exam
</asp:Content>

<asp:Content runat="server" ID="AttemptExamContent" ContentPlaceHolderID="MainContent">
    <div class="attempt-layout">
        <header class="page-header">
            <div class="header-icon">
                <svg viewBox="0 0 24 24"><path d="M9 11l3 3L22 4" /><path d="M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11" /></svg>
            </div>
            <h1><asp:Literal ID="litExamTitle" runat="server" Mode="Encode" Text="Exam" /></h1>
            <p>Answer the questions one by one before the timer ends.</p>
        </header>

        <section class="exam-shell content-card">
            <div class="exam-topbar">
                <div class="exam-progress-info">
                    <span class="exam-progress-label" id="questionCounter">Question 0 of 0</span>
                    <div class="exam-progress-track">
                        <div class="exam-progress-fill" id="questionProgress"></div>
                    </div>
                </div>

                <div class="exam-timer" id="examTimerBox">
                    <svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="9" /><polyline points="12 7 12 12 15 14" /></svg>
                    <span class="exam-timer-label">Time Left</span>
                    <asp:Label ID="lblExamTimer" runat="server" ClientIDMode="Static" CssClass="exam-timer-value" Text="--:--" />
                </div>
            </div>

            <div id="questionContainer" class="attempt-question-list">
                <asp:Repeater ID="rptQuestions" runat="server">
                    <ItemTemplate>
                        <div class="attempt-question" data-question-id='<%# Eval("Id") %>'>
                            <div class="attempt-question-header">
                                <span class="attempt-question-title"><%#: Eval("Title") %></span>
                                <span class="attempt-question-grade">Grade <%# Eval("Grade") %></span>
                            </div>
                            <p class="attempt-question-content"><%#: Eval("Content") %></p>
                            <div class="attempt-option-list">
                                <asp:Repeater runat="server" DataSource='<%# Eval("Options") %>'>
                                    <ItemTemplate>
                                        <label class="attempt-option">
                                            <input type="radio" name="examOption" value='<%# Eval("Id") %>' />
                                            <span><%#: Eval("Content") %></span>
                                        </label>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div id="examEmptyState" class="exam-empty-state">
                <p>No questions found for this exam.</p>
            </div>

            <div class="exam-footer">
                <button type="button" id="btnNextQuestion" class="submit-button exam-next-button">Next</button>
            </div>

            <asp:HiddenField ID="hdnExamTimeLimit" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hdnAnswers" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hdnExamRating" runat="server" ClientIDMode="Static" />

            <asp:Button ID="btnFinishExam" runat="server" ClientIDMode="Static" CssClass="hidden-submit" OnClick="btnFinishExam_Click" CausesValidation="false" />
        </section>
    </div>

    <asp:Panel ID="pnlResultModal" runat="server" ClientIDMode="Static" CssClass="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="resultModalTitle">
        <div class="modal result-modal">
            <div class="modal-header">
                <h2 id="resultModalTitle">Exam Finished</h2>
            </div>

            <p class="token-hint">Your answers were submitted. Here is your result.</p>

            <div class="result-score-box">
                <span class="result-score-label">Total Score</span>
                <div class="result-score-value">
                    <asp:Literal ID="litFinalScore" runat="server" Mode="Encode" Text="0" />
                    <span>/ <asp:Literal ID="litFinalTotalScore" runat="server" Mode="Encode" Text="0" /></span>
                </div>
            </div>

            <div class="result-rating">
                <span class="result-rating-label">Rate this exam</span>
                <div class="star-rating" id="starRating" role="radiogroup" aria-label="Rate this exam">
                    <button type="button" class="star-button" data-value="1" role="radio" aria-checked="false" aria-label="1 star">&#9733;</button>
                    <button type="button" class="star-button" data-value="2" role="radio" aria-checked="false" aria-label="2 stars">&#9733;</button>
                    <button type="button" class="star-button" data-value="3" role="radio" aria-checked="false" aria-label="3 stars">&#9733;</button>
                    <button type="button" class="star-button" data-value="4" role="radio" aria-checked="false" aria-label="4 stars">&#9733;</button>
                    <button type="button" class="star-button" data-value="5" role="radio" aria-checked="false" aria-label="5 stars">&#9733;</button>
                </div>
            </div>

            <div class="modal-actions">
                <asp:LinkButton ID="btnDone" runat="server" ClientIDMode="Static" CssClass="submit-button modal-submit" OnClick="btnDone_Click" CausesValidation="false">Done</asp:LinkButton>
            </div>
        </div>
    </asp:Panel>

    <script src="./Assets/Scripts/AttemptExamScript.js"></script>
</asp:Content>
