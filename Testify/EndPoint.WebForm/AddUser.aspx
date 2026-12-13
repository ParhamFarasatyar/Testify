<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="AddUser.aspx.cs" Inherits="EndPoint.WebForm.AddUser" %>
<%@ Register tagPrefix="string" tagName="StringTextBox" src="Controls/StringTextBox.ascx" %>
<%@ Register tagPrefix="range" tagName="RangeTextBox" src="Controls/RangeTextBox.ascx" %>
<%@ Register tagPrefix="email" tagName="EmailTextBox" src="Controls/EmailTexttBox.ascx" %>
<%@ Register tagPrefix="password" tagName="PasswordTextBox" src="Controls/PasswordTextBox.ascx" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/AddUserStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    Testify - Add User
</asp:Content>

<asp:Content runat="server" ID="AddUserContent" ContentPlaceHolderID="MainContent">
    <header class="page-header">
        <div class="header-icon">
            <svg viewBox="0 0 24 24">
                <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" />
                <circle cx="9" cy="7" r="4" />
                <line x1="19" y1="8" x2="19" y2="14" />
                <line x1="22" y1="11" x2="16" y2="11" />
            </svg>
        </div>
        <h1>Add New User</h1>
        <p>Create a new account in your system</p>
    </header>

    <div id="addForm">

        <div class="form-card">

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

            <div>
                <div class="section-heading">
                    <span class="section-number">01</span>
                    <div>
                        <h2>Personal Information</h2>
                        <p>Enter the user's personal details</p>
                    </div>
                </div>

                <div class="form-grid">

                    <div class="form-group">
                        <label for="<%= tboxFirstName.ClientID %>">First Name</label>
                        <string:StringTextBox 
                            ID="tboxFirstName"
                            runat="server"
                            Placeholder="Enter first name"
                            CssClass="form-control"
                            MaxLength="100"
                            IsRequired="True"
                            RequiredErrorMessage="First name is required"
                            ValidatorsCssClass="validation-message"/>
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
                            IsRequired="True"
                            RequiredErrorMessage="Age required"
                            UseRange="True"
                            RangeErrorMessage="Age must be between 18 and 80"
                            RangeMinValue="18"
                            RangeMaxValue="80"
                            ValidatorsCssClass="validation-message"></range:RangeTextBox>
                    </div>

                    <div class="form-group">
                        <label for="<%= ddlGender.ClientID %>">Gender</label>
                        <asp:DropDownList ID="ddlGender" runat="server"
                            CssClass="form-control">
                            <asp:ListItem Text="Select Gender" Value="" />
                            <asp:ListItem Text="Male" Value="0" />
                            <asp:ListItem Text="Female" Value="1" />
                        </asp:DropDownList>

                        <asp:RequiredFieldValidator ID="rfvGender" runat="server"
                            ControlToValidate="ddlGender"
                            InitialValue=""
                            ErrorMessage="Please select your gender"
                            Display="Dynamic"
                            CssClass="validation-message" />
                    </div>

                </div>
            </div>

            <div class="section-divider"></div>

            <div>
                <div class="section-heading">
                    <span class="section-number">02</span>
                    <div>
                        <h2>Account Information</h2>
                        <p>Set up login credentials for this user</p>
                    </div>
                </div>

                <div class="form-group full-width">
                    <label for="<%= ddlRole.ClientID %>">Role</label>
                    <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Select Role" Value="" />
                        <asp:ListItem Text="Admin" Value="0" />
                        <asp:ListItem Text="Instructor" Value="1" />
                        <asp:ListItem Text="Student" Value="2" />
                    </asp:DropDownList>

                    <asp:RequiredFieldValidator ID="rfvRole" runat="server"
                        ControlToValidate="ddlRole"
                        InitialValue=""
                        ErrorMessage="Please select a role"
                        Display="Dynamic"
                        CssClass="validation-message" />
                </div>

                <div class="form-group full-width">
                    <label for="<%= tboxEmail.ClientID %>">Email Address</label>
                    <email:EmailTextBox
                        ID="tboxEmail"
                        runat="server"
                        Placeholder="example@example.com"
                        CssClass="form-control"
                        MaxLength="250"
                        IsRequired="True"
                        RequiredErrorMessage="Email required"
                        UseRegex="True"
                        RegexErrorMessage="Your email should look like this: abc123@example.com"
                        ValidatorsCssClass="validation-message"/>
                </div>

                <div class="form-grid">

                    <div class="form-group">
                        <label for="<%= tboxPassword.ClientID %>">Password</label>

                        <div class="password-field">
                            <password:PasswordTextBox 
                                ID="tboxPassword"
                                runat="server"
                                Placeholder="Create password"
                                CssClass="form-control"
                                MaxLength="150"
                                IsRequired="True"
                                RequiredErrorMessage="Password required"
                                UseRegex="True"
                                RegexErrorMessage="Password must contain lowercase, uppercase, a digit, one of @ # $, and at least 8 characters."
                                ValidatorsCssClass="validation-message"/>

                            <button type="button"
                                class="password-toggle"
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

                    <div class="form-group">
                        <label for="<%= tboxConfirmPassword.ClientID %>">Confirm Password</label>

                        <div class="password-field">
                            <password:PasswordTextBox
                                ID="tboxConfirmPassword"
                                runat="server"
                                Placeholder="Repeat password"
                                CssClass="form-control"
                                MaxLength="150"
                                IsRequired="True"
                                RequiredErrorMessage="Confirm password required"
                                ValidatorsCssClass="validation-message"/>

                            <button type="button"
                                class="password-toggle"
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

                        <asp:CompareValidator ID="cvConfirmPassword" runat="server"
                            ErrorMessage="Passwords do not match"
                            ControlToCompare="tboxPassword"
                            ControlToValidate="tboxConfirmPassword"
                            Display="Dynamic"
                            CssClass="validation-message" />
                    </div>

                </div>
            </div>

            <div class="form-footer">
                <asp:Button 
                    ID="btnSubmit" runat="server"
                    Text="Create User"
                    CssClass="submit-button"
                    OnClick="btnSubmit_Click"
                    data-loading-disable/>
            </div>

        </div>

    </div>

</asp:Content>
