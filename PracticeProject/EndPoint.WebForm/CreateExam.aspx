<%@ Page Title="Title" Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" CodeBehind="CreateExam.aspx.cs" Inherits="EndPoint.WebForm.CreateExam" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/CreateExamStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    Testify - Create Exam
</asp:Content>

<asp:Content runat="server" ID="CreateExamContent" ContentPlaceHolderID="MainContent">
    <header class="page-header">
        <div class="header-icon">
            <svg viewBox="0 0 24 24">
                <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z" />
                <polyline points="14 2 14 8 20 8" />
                <line x1="12" y1="18" x2="12" y2="12" />
                <line x1="9" y1="15" x2="15" y2="15" />
            </svg>
        </div>
        <h1>Create New Exam</h1>
        <p>Set the exam details and add its questions</p>
    </header>

    <div id="createExamForm">

        <div class="form-card">

            <div class="back-container">
                <asp:HyperLink
                    ID="hlBack"
                    runat="server"
                    NavigateUrl="~/Instructors.aspx"
                    CssClass="back-button">
                <span class="back-icon">&#8592;</span>
                Back to Dashboard
                </asp:HyperLink>
            </div>

            <div>
                <div class="section-heading">
                    <span class="section-number">01</span>
                    <div>
                        <h2>Exam Details</h2>
                        <p>Title, level and time of the exam</p>
                    </div>
                </div>

                <div class="form-group full-width">
                    <label for="<%= tboxTitle.ClientID %>">Title</label>
                    <asp:TextBox
                        ID="tboxTitle"
                        runat="server"
                        CssClass="form-control"
                        Placeholder="Enter exam title"
                        MaxLength="50" />
                    <asp:RequiredFieldValidator
                        ID="rfvTitle"
                        runat="server"
                        ControlToValidate="tboxTitle"
                        ErrorMessage="Title is required (maximum 50 characters)"
                        Display="Dynamic"
                        CssClass="validation-message" />
                </div>

                <div class="form-group full-width">
                    <label for="<%= tboxDescription.ClientID %>">Description</label>
                    <asp:TextBox
                        ID="tboxDescription"
                        runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="3"
                        Placeholder="Say what this exam is about"
                        MaxLength="150" />
                </div>

                <div class="form-grid">

                    <div class="form-group">
                        <label for="<%= ddlState.ClientID %>">State</label>
                        <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Published" Value="Published" />
                            <asp:ListItem Text="Closed" Value="Closed" />
                        </asp:DropDownList>
                    </div>

                    <div class="form-group">
                        <label for="<%= ddlDifficulty.ClientID %>">Difficulty</label>
                        <asp:DropDownList ID="ddlDifficulty" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Beginner" Value="Beginner" />
                            <asp:ListItem Text="MidLevel" Value="MidLevel" />
                            <asp:ListItem Text="Advanced" Value="Advanced" />
                        </asp:DropDownList>
                    </div>

                    <div class="form-group">
                        <label for="<%= tboxTimeLimit.ClientID %>">Time Limit (minutes)</label>
                        <asp:TextBox
                            ID="tboxTimeLimit"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Number"
                            Min="1"
                            placeholder="Enter time limit" />
                        <asp:RequiredFieldValidator
                            ID="rfvTimeLimit"
                            runat="server"
                            ControlToValidate="tboxTimeLimit"
                            ErrorMessage="Time limit is required"
                            Display="Dynamic"
                            CssClass="validation-message" />
                        <asp:RangeValidator
                            ID="rvTimeLimit"
                            runat="server"
                            ControlToValidate="tboxTimeLimit"
                            Type="Integer"
                            MinimumValue="1"
                            MaximumValue="1440"
                            ErrorMessage="Time limit must be between 1 and 1440 minutes"
                            Display="Dynamic"
                            CssClass="validation-message" />
                    </div>

                    <div class="form-group">
                        <label>Negative Point</label>
                        <div class="negative-point-row">
                            <asp:CheckBox
                                ID="chkHasNegativePoint"
                                runat="server"
                                CssClass="check-label"
                                Text="Use negative point" />
                            <asp:TextBox
                                ID="tboxNegativePoint"
                                runat="server"
                                CssClass="form-control negative-point-input"
                                TextMode="Number"
                                Min="1"
                                placeholder="Incorrect answers" />
                        </div>
                        <span class="field-hint">Incorrect answers needed for one negative point</span>
                    </div>

                </div>
            </div>

            <div class="exam-divider"></div>

            <div>
                <div class="section-heading">
                    <span class="section-number">02</span>
                    <div>
                        <h2>Questions</h2>
                        <p>Every question needs exactly four options and one correct answer</p>
                    </div>
                </div>

                <div id="questionList" class="question-list">

                    <div class="question-card">
                        <div class="question-header">
                            <span class="question-number">Question 1</span>
                            <button type="button" class="remove-question" title="Remove question" aria-label="Remove question">
                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                    <polyline points="3 6 5 6 21 6" />
                                    <path d="M19 6l-1 14H6L5 6" />
                                    <path d="M10 11v6" />
                                    <path d="M14 11v6" />
                                    <path d="M9 6V4h6v2" />
                                </svg>
                            </button>
                        </div>

                        <div class="form-grid">
                            <div class="form-group">
                                <label>Question Title</label>
                                <input type="text" class="form-control" data-field="title" maxlength="100" placeholder="Short title" />
                            </div>
                            <div class="form-group">
                                <label>Grade</label>
                                <input type="number" class="form-control" data-field="grade" min="1" value="1" />
                            </div>
                        </div>

                        <div class="form-group full-width">
                            <label>Question Content</label>
                            <textarea class="form-control" data-field="content" rows="3" placeholder="Write the question"></textarea>
                        </div>

                        <div class="option-list">
                            <span class="option-title">Options</span>
                            <label class="option-row">
                                <input type="radio" name="correctOption_0" aria-label="Mark option 1 as correct" />
                                <input type="text" class="form-control" data-field="option" maxlength="150" placeholder="Option 1" />
                            </label>
                            <label class="option-row">
                                <input type="radio" name="correctOption_0" aria-label="Mark option 2 as correct" />
                                <input type="text" class="form-control" data-field="option" maxlength="150" placeholder="Option 2" />
                            </label>
                            <label class="option-row">
                                <input type="radio" name="correctOption_0" aria-label="Mark option 3 as correct" />
                                <input type="text" class="form-control" data-field="option" maxlength="150" placeholder="Option 3" />
                            </label>
                            <label class="option-row">
                                <input type="radio" name="correctOption_0" aria-label="Mark option 4 as correct" />
                                <input type="text" class="form-control" data-field="option" maxlength="150" placeholder="Option 4" />
                            </label>
                        </div>
                    </div>

                </div>

                <button type="button" id="btnAddQuestion" class="add-question-button">
                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                        <line x1="12" y1="5" x2="12" y2="19" />
                        <line x1="5" y1="12" x2="19" y2="12" />
                    </svg>
                    Add Question
                </button>

                <p id="questionError" class="validation-message question-error" role="alert"></p>

                <asp:HiddenField ID="hdnQuestions" runat="server" ClientIDMode="Static" />
            </div>

            <div class="form-footer">
                <asp:Button
                    ID="btnCreateExam"
                    runat="server"
                    Text="Create Exam"
                    CssClass="submit-button"
                    OnClick="btnCreateExam_Click"
                    OnClientClick="return validateExamJson();"
                    data-loading-disable />
            </div>

        </div>

    </div>

    <script src="./Assets/Scripts/CreateExamScript.js"></script>
</asp:Content>