<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="EditUser.aspx.cs" Inherits="EndPoint.WebForm.EditUser" %>
<%@ Register tagPrefix="string" tagName="StringTextBox" src="Controls/StringTextBox.ascx" %>
<%@ Register tagPrefix="range" tagName="RangeTextBox" src="Controls/RangeTextBox.ascx" %>
<%@ Register tagPrefix="email" tagName="EmailTextBox" src="Controls/EmailTexttBox.ascx" %>
<%@ Register tagPrefix="password" tagName="PasswordTextBox" src="Controls/PasswordTextBox.ascx" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/EditUserStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    Testify - Edit User
</asp:Content>

<asp:Content runat="server" ID="EditUserContent" ContentPlaceHolderID="MainContent">
    <div id="editForm">

        <main class="page-container">

            <section class="form-card">

                <div class="form-header">

                    <div class="back-container">
                        <asp:HyperLink
                            ID="hlBack"
                            runat="server"
                            NavigateUrl="~/Administrator.aspx"
                            CssClass="back-button">
                        <span class="back-icon">&#8592;</span>
                        Back to Admin
                        </asp:HyperLink>
                    </div>

                    <div class="header-icon">
                        <svg viewBox="0 0 24 24">
                            <path d="M12 20h9" />
                            <path d="M16.5 3.5a2.12 2.12 0 0 1 3 3L8 18l-4 1 1-4Z" />
                        </svg>
                    </div>

                    <h1>Edit User</h1>
                    <p>Update user information and account details</p>
                </div>

                <div class="form-content">

                    <div class="section-heading">
                        <span class="section-number">01</span>
                        <h2>Personal Information</h2>
                    </div>

                    <div class="form-grid">

                        <div class="form-group">
                            <label for="<%= tboxFirstName.ClientID %>">First Name</label>
                            <string:StringTextBox
                                ID="tboxFirstName"
                                runat="server"
                                Placeholder="Enter first name" 
                                CssClass="form-control"
                                MaxLength="100" />
                        </div>

                        <div class="form-group">
                            <label for="<%= tboxLastName.ClientID %>">Last Name</label>
                            <string:StringTextBox
                                ID="tboxLastName"
                                runat="server"
                                Placeholder="Enter last name"
                                CssClass="form-control"
                                MaxLength="100" />
                        </div>

                        <div class="form-group">
                            <label for="<%= tboxAge.ClientID %>">Age</label>
                            <range:RangeTextBox
                                ID="tboxAge"
                                runat="server"
                                Placeholder="Enter age"
                                CssClass="form-control"
                                UseRange="True"
                                RangeErrorMessage="Age should be between 18 to 80"
                                RangeMinValue="18" 
                                RangeMaxValue="80"
                                ValidatorsCssClass="validation-message"></range:RangeTextBox>
                        </div>

                        <div class="form-group">
                            <label for="<%= ddlGender.ClientID %>">Gender</label>
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-control">
                                <asp:ListItem Text="Select Gender" Value="" />
                                <asp:ListItem Text="Male" Value="0" />
                                <asp:ListItem Text="Female" Value="1" />
                            </asp:DropDownList>
                        </div>

                    </div>

                    <div class="section-heading account-heading">
                        <span class="section-number">02</span>
                        <h2>Account Information</h2>
                    </div>

                    <div class="form-grid">

                        <div class="form-group">
                            <label for="<%= ddlRole.ClientID %>">Role</label>
                            <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control">
                                <asp:ListItem Text="Select Role" Value="" />
                                <asp:ListItem Text="Admin" Value="0" />
                                <asp:ListItem Text="Instructor" Value="1" />
                                <asp:ListItem Text="Student" Value="2" />
                            </asp:DropDownList>
                        </div>

                        <div class="form-group">
                            <label for="<%= tboxEmail.ClientID %>">Email Address</label>
                            <email:EmailTextBox 
                                ID="tboxEmail"
                                runat="server"
                                Placeholder="name@example.com"
                                CssClass="form-control"
                                MaxLength="250"
                                UseRegex="True"
                                RegexErrorMessage="Your email should look like this: abc123@example.com"
                                ValidatorsCssClass="validation-message"/>
                        </div>

                        <div class="form-group password-group">
                            <label for="<%= tboxPassword.ClientID %>">New Password</label>
                            <div class="password-field">
                                <password:PasswordTextBox 
                                    ID="tboxPassword"
                                    runat="server"
                                    Placeholder="Enter new password"
                                    CssClass="form-control"
                                    MaxLength="150" 
                                    UseRegex="True"
                                    RegexErrorMessage="Password must contain lowercase, uppercase, a digit, one of @ # $, and at least 8 characters."
                                    ValidatorsCssClass="validation-message"/>
                                <button type="button" class="password-toggle"
                                    onclick="togglePassword(this)"
                                    aria-label="Show password">
                                    <svg class="eye-icon" viewBox="0 0 24 24">
                                        <path d="M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7-10-7-10-7Z" />
                                        <circle cx="12" cy="12" r="3" />
                                    </svg>
                                    <svg class="eye-off-icon" viewBox="0 0 24 24">
                                        <path d="m3 3 18 18" />
                                        <path d="M10.6 10.6a2 2 0 0 0 2.8 2.8" />
                                        <path d="M9.9 5.2A11 11 0 0 1 12 5c6.4 0 10 7 10 7a16 16 0 0 1-3.1 3.8" />
                                        <path d="M6.2 6.2C3.5 8 2 12 2 12s3.6 7 10 7a10 10 0 0 0 4-.8" />
                                    </svg>
                                </button>
                            </div>
                        </div>
                    </div>

                    <div class="form-footer">
                        <asp:Button
                            ID="btnSubmit"
                            runat="server"
                            Text="Save Changes"
                            CssClass="btn-submit"
                            OnClick="btnSubmit_Click" 
                            data-loading-disable/>
                    </div>
                </div>
            </section>
        </main>
    </div>
</asp:Content>
