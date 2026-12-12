<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="Instructors.aspx.cs" Inherits="EndPoint.WebForm.Instructors" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <style>
        .dashboard-layout { display: grid; grid-template-columns: 260px 1fr; gap: 24px; align-items: start; max-width: 1240px; margin: 0 auto; }
        .side-menu { position: sticky; top: 90px; padding: 24px 20px; }
        .profile-link { display: flex; flex-direction: column; align-items: center; gap: 10px; text-align: center; }
        .profile-avatar { display: grid; place-items: center; width: 96px; height: 96px; color: var(--accent); background: var(--accent-soft); border: 2px solid var(--stroke-strong); border-radius: 50%; box-shadow: 0 0 28px rgba(59, 130, 246, .18); transition: transform .25s var(--ease), border-color .25s var(--ease); }
        .profile-avatar:hover { transform: scale(1.04); border-color: var(--accent); }
        .profile-avatar svg { width: 46px; height: 46px; fill: none; stroke: currentColor; stroke-width: 1.6; stroke-linecap: round; stroke-linejoin: round; }
        .profile-name { color: var(--text); font-size: 16px; font-weight: 700; }
        .profile-role { color: var(--muted); font-size: 12px; letter-spacing: .4px; }
        .profile-panel { margin-top: 16px; padding: 14px; background: rgba(8, 14, 26, .45); border: 1px solid var(--stroke-soft); border-radius: var(--radius-sm); }
        .profile-panel .detail-item { margin-bottom: 10px; }
        .profile-panel .detail-item:last-child { margin-bottom: 0; }
        .side-menu .menu { display: flex; flex-direction: column; gap: 10px; margin-top: 20px; }
        .side-menu .menu-link { display: inline-flex; align-items: center; justify-content: center; gap: 8px; width: 100%; min-height: 44px; padding: 10px 14px; border-radius: var(--radius-sm); font-size: 13px; font-weight: 650; transition: all .25s var(--ease); }
        .main-panel { min-width: 0; }
        @media (max-width: 900px) { .dashboard-layout { grid-template-columns: 1fr; } .side-menu { position: static; } }
    </style>
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    PracticeProject - Instructors
</asp:Content>

<asp:Content runat="server" ID="InstructorsContent" ContentPlaceHolderID="MainContent">
    <div class="dashboard-layout">
        <aside class="side-menu content-card">
            <asp:LinkButton ID="btnProfile" runat="server" CssClass="profile-link" OnClick="btnProfile_Click" ToolTip="View profile">
                <span class="profile-avatar">
                    <svg viewBox="0 0 24 24"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" /><circle cx="9" cy="7" r="4" /></svg>
                </span>
                <span class="profile-name"><asp:Label ID="lblProfileName" runat="server" Text="Instructor" /></span>
                <span class="profile-role">Instructor</span>
            </asp:LinkButton>

            <asp:Panel ID="pnlProfile" runat="server" CssClass="profile-panel" Visible="false">
                <div class="detail-item"><label>Name</label><pre><asp:Label ID="lblProfileFullName" runat="server" Text="-" /></pre></div>
                <div class="detail-item"><label>Email</label><pre><asp:Label ID="lblProfileEmail" runat="server" Text="-" /></pre></div>
                <div class="detail-item"><label>Role</label><pre><asp:Label ID="lblProfileRole" runat="server" Text="Instructor" /></pre></div>
                <div class="detail-item"><label>Rating</label><pre><asp:Label ID="lblProfileRating" runat="server" Text="No rating yet" /></pre></div>
                <div class="detail-item"><asp:LinkButton ID="btnCloseProfile" runat="server" CssClass="back-button" OnClick="btnCloseProfile_Click">Close</asp:LinkButton></div>
            </asp:Panel>

            <div class="menu">
                <asp:LinkButton ID="btnCreateExam" runat="server" CssClass="menu-link add-user-button" OnClick="btnCreateExam_Click">
                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="5" x2="12" y2="19" /><line x1="5" y1="12" x2="19" y2="12" /></svg>
                    Create Exam
                </asp:LinkButton>
                <asp:LinkButton ID="btnEditExam" runat="server" CssClass="menu-link edit-button" OnClick="btnEditExam_Click">
                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 20h9" /><path d="M16.5 3.5a2.12 2.12 0 0 1 3 3L8 18l-4 1 1-4Z" /></svg>
                    Edit Exam
                </asp:LinkButton>
                <asp:LinkButton ID="btnDeleteExam" runat="server" CssClass="menu-link delete-button" OnClick="btnDeleteExam_Click" OnClientClick="return confirm('Are you sure you want to delete this exam?');">
                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6" /><path d="M19 6l-1 14H6L5 6" /><path d="M10 11v6" /><path d="M14 11v6" /><path d="M9 6V4h6v2" /></svg>
                    Delete Exam
                </asp:LinkButton>
            </div>
        </aside>

        <section class="main-panel">
            <header class="page-header">
                <div class="header-icon">
                    <svg viewBox="0 0 24 24"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" /><circle cx="9" cy="7" r="4" /><path d="M22 21v-2a4 4 0 0 0-3-3.87" /><path d="M16 3.13a4 4 0 0 1 0 7.75" /></svg>
                </div>
                <h1>Instructors Dashboard</h1>
                <p>Manage your exams and view student results</p>
            </header>

            <div class="content-card">
                <div id="searchBox">
                    <asp:TextBox ID="txtSearchExam" runat="server" CssClass="form-control" Placeholder="Search exams by title" MaxLength="100" />
                    <asp:LinkButton ID="btnSearch" runat="server" CssClass="search-button" OnClick="btnSearch_Click" ToolTip="Search">
                        <svg xmlns="http://www.w3.org/2000/svg" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"></circle><line x1="21" y1="21" x2="16.65" y2="16.65"></line></svg>
                    </asp:LinkButton>
                    <asp:Button ID="btnAddExam" runat="server" Text="New Exam" CssClass="add-user-button" OnClick="btnAddExam_Click" />
                </div>
                <div class="table-wrapper">
                    <asp:GridView ID="gvExams" runat="server" CssClass="data-grid" AutoGenerateColumns="false" EmptyDataText="No exams found">
                        <Columns>
                            <asp:TemplateField HeaderText="Title"><ItemTemplate><%# Eval("Title") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Difficulty"><ItemTemplate><%# Eval("Difficulty") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Duration"><ItemTemplate><%# Eval("Duration") %> min</ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Questions"><ItemTemplate><%# Eval("QuestionCount") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Created"><ItemTemplate><%# Eval("CreatedDate", "{0:yyyy-MM-dd}") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditExam" CommandArgument='<%# Eval("Id") %>' CssClass="action-button edit-button" ToolTip="Edit Exam">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 20h9" /><path d="M16.5 3.5a2.12 2.12 0 0 1 3 3L8 18l-4 1 1-4Z" /></svg>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteExam" CommandArgument='<%# Eval("Id") %>' CssClass="action-button delete-button" ToolTip="Delete Exam" OnClientClick="return confirm('Are you sure you want to delete this exam?');">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6" /><path d="M19 6l-1 14H6L5 6" /><path d="M10 11v6" /><path d="M14 11v6" /><path d="M9 6V4h6v2" /></svg>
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
</asp:Content>
