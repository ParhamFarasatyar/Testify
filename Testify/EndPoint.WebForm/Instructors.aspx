<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="Instructors.aspx.cs" Inherits="EndPoint.WebForm.Instructors" %>
<%@ Register tagPrefix="string" tagName="StringTextBox" src="Controls/StringTextBox.ascx" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/DashboardStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    Testify - Instructors
</asp:Content>

<asp:Content runat="server" ID="InstructorsContent" ContentPlaceHolderID="MainContent">
    <div class="dashboard-layout">
        <aside class="side-menu content-card">
            <asp:LinkButton ID="btnProfile" runat="server" CssClass="profile-link" OnClick="btnProfile_Click" ToolTip="View profile">
                <span class="profile-avatar">
                    <svg viewBox="0 0 24 24"><path d="M19 21v-2a4 4 0 0 0-4-4H9a4 4 0 0 0-4 4v2" /><circle cx="12" cy="7" r="4" /></svg>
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
                    <string:StringTextBox ID="tboxSearchExam" runat="server" CssClass="form-control" Placeholder="Search exams by title" MaxLength="100" />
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
                            <asp:TemplateField HeaderText="Duration"><ItemTemplate><%# Eval("TimeLimit") %> min</ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="State"><ItemTemplate><%# Eval("State") %> min</ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Created"><ItemTemplate><%# Eval("CreatedAt", "{0:yyyy-MM-dd}") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Modified"><ItemTemplate><%# Eval("UpdatedAt", "{0:yyyy-MM-dd}") %></ItemTemplate></asp:TemplateField>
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
