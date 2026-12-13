<%@ Page Language="C#" MasterPageFile="MasterPages/MainMaster.Master" CodeBehind="Error.aspx.cs" Inherits="EndPoint.WebForm.Error" %>

<asp:Content ID="HeadSection" runat="server" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/ErrorStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="TitleSection" runat="server" ContentPlaceHolderID="TitleContent">Testify - Error</asp:Content>

<asp:Content ID="ErrorContent" runat="server" ContentPlaceHolderID="MainContent">
    <main class="error-container">

        <section class="error-card">

            <div class="error-icon">
                <svg viewBox="0 0 24 24">
                    <path d="M12 9v4" />
                    <path d="M12 17h.01" />
                    <path d="M10.3 3.9 2.5 17.4A2 2 0 0 0 4.2 20.5h15.6a2 2 0 0 0 1.7-3.1L13.7 3.9a2 2 0 0 0-3.4 0Z" />
                </svg>
            </div>

            <span class="error-label">OOPS! SOMETHING WENT WRONG</span>

            <h1>Something Went Wrong</h1>

            <p class="error-description">
                We're sorry, but something unexpected happened
                while processing your request.
            </p>

            <div class="error-divider"></div>

            <div class="error-details">
                <span class="error-code">500</span>
                <span class="error-code-description">
                    INTERNAL SERVER ERROR
                </span>
            </div>

            <p class="error-help">
                Don't worry, your request may succeed if you try again.
                If the problem persists, please contact support.
            </p>

            <a href="./" class="home-button">
                <svg viewBox="0 0 24 24">
                    <path d="m3 10 9-7 9 7" />
                    <path d="M5 9v12h14V9" />
                    <path d="M9 21v-7h6v7" />
                </svg>
                Back to Home
            </a>

            <p class="footer-text">
                Testify &copy; 2026
            </p>

        </section>

    </main>
</asp:Content>