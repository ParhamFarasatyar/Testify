<%@ Page Title="Edit Exam" Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" CodeBehind="EditExam.aspx.cs" Inherits="EndPoint.WebForm.EditExam" %>
<%@ Register tagPrefix="string" tagName="StringTextBox" src="Controls/StringTextBox.ascx" %>
<%@ Register tagPrefix="range" tagName="RangeTextBox" src="Controls/RangeTextBox.ascx" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/EditExamStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    Testify - Edit Exam
</asp:Content>

<asp:Content runat="server" ID="EditExamContent" ContentPlaceHolderID="MainContent">
    <header class="page-header">
        <div class="header-icon">
            <svg viewBox="0 0 24 24">
                <path d="M12 20h9" />
                <path d="M16.5 3.5a2.12 2.12 0 0 1 3 3L8 18l-4 1 1-4Z" />
            </svg>
        </div>
        <h1>Edit Exam</h1>
        <p>Update the exam details and its questions</p>
    </header>

    <div id="editExamForm">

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
                    <string:StringTextBox
                        ID="tboxTitle"
                        runat="server"
                        CssClass="form-control"
                        Placeholder="Enter exam title"
                        MaxLength="50"/>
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
                            <asp:ListItem Text="Published" Value="0" />
                            <asp:ListItem Text="Closed" Value="1" />
                        </asp:DropDownList>
                    </div>

                    <div class="form-group">
                        <label for="<%= ddlDifficulty.ClientID %>">Difficulty</label>
                        <asp:DropDownList ID="ddlDifficulty" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Beginner" Value="0" />
                            <asp:ListItem Text="MidLevel" Value="1" />
                            <asp:ListItem Text="Advanced" Value="2" />
                        </asp:DropDownList>
                    </div>

                    <div class="form-group">
                        <label for="<%= tboxTimeLimit.ClientID %>">Time Limit (minutes)</label>
                        <range:RangeTextBox
                            ID="tboxTimeLimit"
                            runat="server"
                            CssClass="form-control"
                            Placeholder="Enter time limit"
                            UseRange="True"
                            RangeErrorMessage="Time limit must be between 1 and 180 minutes"
                            RangeMinValue="1"
                            RangeMaxValue="180"/>
                    </div>

                    <div class="form-group">
                        <label>Negative Point</label>
                        <div class="negative-point-row">
                            <asp:CheckBox
                                ID="chkHasNegativePoint"
                                runat="server"
                                CssClass="check-label"
                                Text="Use negative point" />
                            <range:RangeTextBox
                                ID="tboxNegativePoint"
                                runat="server"
                                CssClass="form-control negative-point-input"
                                Placeholder="Incorrect answers" />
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

                <div id="questionList" class="question-list"></div>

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
                    ID="btnSaveExam"
                    runat="server"
                    Text="Save Changes"
                    CssClass="submit-button"
                    OnClick="btnSaveExam_Click"
                    OnClientClick="return validateExamJson();"
                    data-loading-disable />
            </div>

        </div>

    </div>

    <script src="./Assets/Scripts/EditExamScript.js"></script>
</asp:Content>
