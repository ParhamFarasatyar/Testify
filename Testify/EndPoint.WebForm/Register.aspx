<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="EndPoint.WebForm.Register" %>
<%@ Register tagPrefix="string" tagName="StringTextBox" src="Controls/StringTextBox.ascx" %>
<%@ Register tagPrefix="range" tagName="RangeTextBox" src="Controls/RangeTextBox.ascx" %>
<%@ Register tagPrefix="email" tagName="EmailTextBox" src="Controls/EmailTexttBox.ascx" %>
<%@ Register tagPrefix="password" tagName="PasswordTextBox" src="Controls/PasswordTextBox.ascx" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/RegisterStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    Testify - Register
</asp:Content>

<asp:Content runat="server" ID="RegisterContent" ContentPlaceHolderID="MainContent">
    <div class="register-container">
        <section class="register-card">
            <header class="register-header">
                <span class="register-label">CREATE YOUR ACCOUNT</span>
                <h1 id="headerText">Registration</h1>
                <p class="register-description">
                    Join Testify and create your account.
                </p>
            </header>

            <div class="register-fields">
                <string:StringTextBox
                    ID="tboxFirstName"
                    runat="server"
                    Placeholder="First Name"
                    CssClass="form-control"
                    MaxLength="100"
                    IsRequired="True"
                    RequiredErrorMessage="First name required">
                </string:StringTextBox>

                <string:StringTextBox
                    ID="tboxLastName"
                    runat="server"
                    Placeholder="Last Name"
                    CssClass="form-control"
                    MaxLength="100">
                </string:StringTextBox>

                <range:RangeTextBox
                    ID="tboxAge"
                    runat="server"
                    Placeholder="Age"
                    CssClass="form-control"
                    IsRequired="True"
                    RequiredErrorMessage="Age required"
                    UseRange="True"
                    RangeErrorMessage="Age should between 18 to 80"
                    RangeMinValue="18"
                    RangeMaxValue="80">
                </range:RangeTextBox>

                <asp:DropDownList
                    ID="ddlGender"
                    runat="server"
                    CssClass="form-control">
                    <asp:ListItem Text="Select Gender" Value="" />
                    <asp:ListItem Text="Male" Value="0" />
                    <asp:ListItem Text="Female" Value="1" />
                </asp:DropDownList>
                <asp:RequiredFieldValidator
                    ID="rfvGender"
                    CssClass="validation-message"
                    runat="server"
                    ControlToValidate="ddlGender"
                    InitialValue=""
                    ErrorMessage="Please select your gender"
                    Display="Dynamic">
                </asp:RequiredFieldValidator>

                <asp:DropDownList
                    ID="ddlRole"
                    runat="server"
                    CssClass="form-control">
                    <asp:ListItem Text="Select Role" Value="" />
                    <asp:ListItem Text="Instructor" Value="1" />
                    <asp:ListItem Text="Student" Value="2" />
                </asp:DropDownList>
                <asp:RequiredFieldValidator
                    ID="rfvRole"
                    CssClass="validation-message"
                    runat="server"
                    ControlToValidate="ddlRole"
                    InitialValue=""
                    ErrorMessage="Please select your role"
                    Display="Dynamic">
                </asp:RequiredFieldValidator>

                <email:EmailTextBox
                    ID="tboxEmail"
                    runat="server"
                    Placeholder="Email"
                    CssClass="form-control"
                    MaxLength="250"
                    IsRequired="True"
                    RequiredErrorMessage="Email required"
                    UseRegex="True"
                    RegexErrorMessage="Your email should like this: abc123@example.com"
                    ValidatorsCssClass="validation-message">
                </email:EmailTextBox>

                <div class="password-field">
                    <password:PasswordTextBox
                        ID="tboxPassword"
                        runat="server"
                        Placeholder="Password"
                        CssClass="form-control"
                        TextMode="Password"
                        MaxLength="150"
                        IsRequired="True"
                        RequiredErrorMessage="Password required"
                        UseRegex="True"
                        RegexErrorMessage="Your password should like this: <br/> * Should contain lower case letters <br/> * Should contain upper case letters <br/> * Should contain digits <br/> * Should contain at least one of these @, #, $ <br/> * Should be at least 8 characters"
                        ValidatorsCssClass="validation-message">
                    </password:PasswordTextBox>

                    <button
                        type="button"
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

                <div class="password-field">
                    <password:PasswordTextBox
                        ID="tboxConfirmPassword"
                        runat="server"
                        Placeholder="Confirm Password"
                        CssClass="form-control"
                        MaxLength="150"
                        IsRequired="True"
                        RequiredErrorMessage="Confirm Password required"
                        ValidatorsCssClass="validation-message">
                    </password:PasswordTextBox>

                    <button
                        type="button"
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
                <asp:CompareValidator
                    ID="cvConfirmPassword"
                    CssClass="validation-message"
                    runat="server"
                    ErrorMessage="Password doesn't match"
                    ControlToCompare="tboxPassword"
                    ControlToValidate="tboxConfirmPassword"
                    Display="Dynamic"
                   >
                </asp:CompareValidator>

                <asp:Button
                    ID="btnSubmit"
                    runat="server"
                    Text="Create Account"
                    CssClass="register-submit"
                    OnClick="btnSubmit_Click" 
                    data-loading-disable/>

                <div id="linkToLogin">
                    <span>Already registered?</span>
                    <a href="./Login.aspx">Login</a>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
