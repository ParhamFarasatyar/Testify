<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="HomePage.aspx.cs" Inherits="EndPoint.WebForm.HomePage" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/HomePageStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="HomeContent" ContentPlaceHolderID="MainContent">
    <section class="hero">
        <div class="badge">
            ✦ &nbsp; Welcome to Testify
        </div>
        <h1>A Project <span>For CRUD Operation</span></h1>
        <p>
            Welcome to Practice Project!
        An environment for managing users with admin accessibility
        </p>
    </section>

    <section class="auth-container">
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
    </section>
</asp:Content>
