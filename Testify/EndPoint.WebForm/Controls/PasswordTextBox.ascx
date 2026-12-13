<%@ Control Language="C#" CodeBehind="PasswordTextBox.ascx.cs" Inherits="EndPoint.WebForm.Controls.PasswordTextBox" %>

<asp:TextBox 
    ID="tboxInput"
    runat="server"
    TextMode="Password"></asp:TextBox>
    
<asp:RequiredFieldValidator 
    ID="rfvInput"
    runat="server"
    Display="Dynamic"
    CssClass="validation-message"
    ErrorMessage="Required field"
    ControlToValidate="tboxInput"
    Enabled="False"></asp:RequiredFieldValidator>
    
<asp:RegularExpressionValidator 
    ID="revInput"
    runat="server"
    Display="Dynamic"
    CssClass="validation-message"
    ErrorMessage="Invalid password"
    ControlToValidate="tboxInput"
    ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@#$]).{8,}$"
    Enabled="False"></asp:RegularExpressionValidator>