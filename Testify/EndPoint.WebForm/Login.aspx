<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="EndPoint.WebForm.Login" %>
<%@ Register tagPrefix="email" tagName="EmailTextBox" src="Controls/EmailTexttBox.ascx" %>
<%@ Register tagPrefix="password" tagName="PasswordTextBox" src="Controls/PasswordTextBox.ascx" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/LoginStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    Testify - Login
</asp:Content>

<asp:Content runat="server" ID="LoginContent" ContentPlaceHolderID="MainContent">
    <div class="login-container">
        <section class="login-card">

            <div class="login-icon">
                <svg viewBox="0 0 24 24">
                    <path d="M15 3h4a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-4" />
                    <path d="M10 17l5-5-5-5" />
                    <path d="M15 12H3" />
                </svg>
            </div>

            <span class="login-label">WELCOME BACK</span>

            <h1 id="headerText">Login</h1>

            <p class="login-description">
                Sign in to your account to continue.
       
            </p>

            <div class="login-divider"></div>

            <div class="form-fields">

                <div class="form-group">
                    <email:EmailTextBox
                        ID="tboxEmail"
                        runat="server"
                        Placeholder="Email"
                        CssClass="form-control"
                        MaxLength="250"
                        IsRequired="True"
                        RequiredErrorMessage="Email required"
                        UseRegex="True"
                        RegexErrorMessage="Your email should look like this: abc123@example.com"
                        ValidatorsCssClass="validation-message">
                    </email:EmailTextBox>
                </div>

                <div class="form-group">
                    <div class="password-field">
                        <password:PasswordTextBox
                            ID="tboxPassword"
                            runat="server"
                            Placeholder="Password"
                            CssClass="form-control"
                            MaxLength="150"
                            IsRequired="True"
                            RequiredErrorMessage="Password required"
                            UseRegex="True"
                            RegexErrorMessage="Password must contain lowercase, uppercase, a digit, one of @ # $, and at least 8 characters."
                            ValidatorsCssClass="validation-message">
                        </password:PasswordTextBox>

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

                <asp:Button
                    ID="btnSubmit"
                    runat="server"
                    Text="Sign In"
                    CssClass="login-button"
                    OnClick="btnSubmit_Click" 
                    data-loading-disable/>

                <div class="register-link">
                    <span>Don't have an account?</span>
                    <a href="./Register.aspx">Register</a>
                </div>
            </div>

        </section>
    </div>

</asp:Content>
