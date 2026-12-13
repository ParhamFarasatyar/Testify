<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AccessDenied.aspx.cs" Inherits="EndPoint.WebForm.AccessDenied" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="./Assets/Styles/Theme.css" />
    <link rel="stylesheet" href="./Assets/Styles/AccessDeniedStyle.css" />
    <title>Testify - Access Denied</title>
</head>

<body>
    <form id="form1" runat="server">
        <main class="error-container">
            <section class="error-card">

                <div class="error-icon">
                    <span>403</span>
                </div>

                <span class="error-label">ACCESS RESTRICTED</span>

                <h1>Access Denied!</h1>

                <p class="error-description">
                    Sorry, you don't have permission to access this page.
                    Please contact your administrator if you believe
                    this is a mistake.
               
                </p>

                <div class="error-divider"></div>

                <p class="error-code">
                    ERROR CODE: <strong>403 FORBIDDEN</strong>
                </p>

                <a onclick="history.back(); return false;" href="#" class="home-button">
                    <span>Return</span>
                    <span class="arrow">→</span>
                </a>

                <p class="footer-text">
                    Testify &copy; 2026
               
                </p>

            </section>
        </main>
    </form>
</body>
</html>
