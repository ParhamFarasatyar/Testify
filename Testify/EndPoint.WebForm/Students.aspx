<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="Students.aspx.cs" Inherits="EndPoint.WebForm.Students" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/DashboardStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    Testify - Students
</asp:Content>

<asp:Content runat="server" ID="StudentsContent" ContentPlaceHolderID="MainContent">
    <div class="dashboard-layout">
        <aside class="side-menu content-card">
            <asp:LinkButton ID="btnProfile" runat="server" CssClass="profile-link" OnClick="btnProfile_Click" ToolTip="View profile">
                <span class="profile-avatar">
                    <svg viewBox="0 0 24 24"><path d="M19 21v-2a4 4 0 0 0-4-4H9a4 4 0 0 0-4 4v2" /><circle cx="12" cy="7" r="4" /></svg>
                </span>
                <span class="profile-name"><asp:Label ID="lblProfileName" runat="server" Text="Student" /></span>
                <span class="profile-role">Student</span>
            </asp:LinkButton>

            <asp:Panel ID="pnlProfile" runat="server" CssClass="profile-panel" Visible="false">
                <div class="detail-item"><label>Name</label><pre><asp:Label ID="lblProfileFullName" runat="server" Text="-" /></pre></div>
                <div class="detail-item"><label>Email</label><pre><asp:Label ID="lblProfileEmail" runat="server" Text="-" /></pre></div>
                <div class="detail-item"><label>Level</label><pre><asp:Label ID="lblProfileLevel" runat="server" Text="-" /></pre></div>
                <div class="detail-item"><label>XP</label><pre><asp:Label ID="lblProfileXp" runat="server" Text="0" /></pre></div>
                <div class="detail-item"><asp:LinkButton ID="btnCloseProfile" runat="server" CssClass="back-button" OnClick="btnCloseProfile_Click">Close</asp:LinkButton></div>
            </asp:Panel>

            <div class="menu">
                <asp:LinkButton ID="btnJoinExam" runat="server" CssClass="menu-link add-user-button" OnClick="btnJoinExam_Click" OnClientClick="openJoinExamModal(); return false;">
                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M15 3h4a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-4" /><polyline points="10 17 15 12 10 7" /><line x1="15" y1="12" x2="3" y2="12" /></svg>
                    Join Exam
                </asp:LinkButton>
            </div>
        </aside>

        <section class="main-panel">
            <header class="page-header">
                <div class="header-icon">
                    <svg viewBox="0 0 24 24"><path d="M22 10v6M2 10l10-5 10 5-10 5z" /><path d="M6 12v5c3 3 9 3 12 0v-5" /></svg>
                </div>
                <h1>Students Dashboard</h1>
                <p>View your answered exams and results</p>
            </header>

            <div class="content-card">
                <div class="table-wrapper">
                    <asp:GridView ID="gvAnswers" runat="server" CssClass="data-grid" AutoGenerateColumns="false" EmptyDataText="No answered exams found">
                        <Columns>
                            <asp:TemplateField HeaderText="Exam"><ItemTemplate><%# Eval("Title") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Instructor"><ItemTemplate><%# Eval("FirstName") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Date"><ItemTemplate><%# Eval("Date", "{0:yyyy-MM-dd}") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Score"><ItemTemplate><%# Eval("EarnedScore") %> / <%# Eval("TotalScore") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Rating"><ItemTemplate><%# Eval("Rate") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Detail">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnDetail" runat="server" CommandName="ViewDetail" CommandArgument='<%# Eval("Id") %>' CssClass="action-button detail-button" ToolTip="View Result">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z" /><circle cx="12" cy="12" r="3" /></svg>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <div id="pagination">
                    <asp:LinkButton ID="btnPrevious" runat="server" CssClass="pagination-button" OnClick="btnPrevious_Click" Text="Previous" />
                    <asp:Label ID="lblCurrentPage" runat="server" CssClass="page-info" />
                    <asp:LinkButton ID="btnNext" runat="server" CssClass="pagination-button" OnClick="btnNext_Click" Text="Next" />
                </div>
            </div>
        </section>
    </div>

    <div id="joinExamModal" class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="joinExamTitle">
        <div class="modal token-modal">
            <div class="modal-header">
                <h2 id="joinExamTitle">Join Exam</h2>
                <button type="button" class="close-button" data-close-modal="joinExamModal" aria-label="Close">&times;</button>
            </div>
            <p class="token-hint">Enter the exam token from your instructor.</p>
            <div class="form-group">
                <label for="joinExamToken">Exam Token</label>
                <input type="text" id="joinExamToken" class="form-control" placeholder="exam_..." maxlength="100" autocomplete="off" />
                <span id="joinExamError" class="validation-message" role="alert"></span>
            </div>
            <div class="modal-actions">
                <button type="button" class="secondary-button" data-close-modal="joinExamModal">Cancel</button>
                <button type="button" id="btnSubmitJoinExam" class="submit-button modal-submit">Continue</button>
            </div>
        </div>
    </div>

    <div id="examPreviewModal" class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="examPreviewHeading">
        <div class="modal token-modal exam-preview-modal">
            <div class="modal-header">
                <h2 id="examPreviewHeading">Exam Details</h2>
                <button type="button" class="close-button" data-close-modal="examPreviewModal" aria-label="Close">&times;</button>
            </div>
            <p class="token-hint">Check the exam details before you start.</p>
            <div class="exam-preview-list">
                <div class="exam-preview-item"><span>Title</span><strong id="examPreviewTitle">-</strong></div>
                <div class="exam-preview-item"><span>Instructor</span><strong id="examPreviewInstructor">-</strong></div>
                <div class="exam-preview-item"><span>Difficulty</span><strong id="examPreviewDifficulty">-</strong></div>
                <div class="exam-preview-item"><span>Duration</span><strong id="examPreviewDuration">-</strong></div>
                <div class="exam-preview-item"><span>Total Score</span><strong id="examPreviewTotalScore">-</strong></div>
            </div>
            <div class="exam-preview-description">
                <span>Description</span>
                <p id="examPreviewDescription">-</p>
            </div>
            <div class="modal-actions">
                <button type="button" class="secondary-button" data-close-modal="examPreviewModal">Cancel</button>
                <button type="button" id="btnStartExam" class="submit-button modal-submit">Start Exam</button>
            </div>
        </div>
    </div>

    <script src="./Assets/Scripts/JoinExamScript.js"></script>
</asp:Content>
