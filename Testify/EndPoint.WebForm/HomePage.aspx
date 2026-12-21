<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="HomePage.aspx.cs" Inherits="EndPoint.WebForm.HomePage" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/HomePageStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="HomeContent" ContentPlaceHolderID="MainContent">
    <section class="hero">
        <div class="badge">
            ✦ &nbsp; Welcome to Testify
        </div>
        <h1>A Project <span>For Train Your Brain</span></h1>
        <p>
            Welcome to Testify!
        An environment for managing exams and answering them by students
        </p>
    </section>

    <asp:Panel ID="pnlGuest" runat="server" CssClass="auth-container">
        <div class="auth-card">
            <div class="card-icon icon-primary">
                ↗
            </div>
            <h2>Welcome Back!</h2>
            <p>
                If you have already created an account, log in to access your user interface.
            </p>
            <a href="Login.aspx" class="cta-button cta-primary">Log In
            </a>
        </div>

        <div class="auth-card">
            <div class="card-icon icon-success">
                +
            </div>

            <h2>Join Us!</h2>

            <p>
                Don't have an account yet? Sign up now and start your journey.
            </p>
            <a href="Register.aspx" class="cta-button cta-secondary">Register New Account
            </a>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlLoggedIn" runat="server" CssClass="auth-container single" Visible="false">
        <div class="auth-card">
            <div class="card-icon icon-primary">
                ↗
            </div>
            <h2>Hello, <asp:Literal ID="litUserName" runat="server" Mode="Encode" /></h2>
            <p>
                You are logged in as <asp:Literal ID="litUserRole" runat="server" Mode="Encode" />. Go to your dashboard to continue.
            </p>
            <asp:HyperLink ID="hlDashboard" runat="server" CssClass="cta-button cta-primary" Text="Go to Dashboard" />
        </div>
    </asp:Panel>
</asp:Content>
