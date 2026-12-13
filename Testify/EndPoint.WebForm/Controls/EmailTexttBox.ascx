<%@ Control Language="C#" CodeBehind="EmailTexttBox.ascx.cs" Inherits="EndPoint.WebForm.Controls.EmailTexttBox" %>

<asp:TextBox 
    ID="tboxInput"
    runat="server"
    TextMode="Email"></asp:TextBox>
    
<asp:RequiredFieldValidator 
    ID="rfvInput"
    runat="server"
    Display="Dynamic"
    CssClass="validation-message"
    ControlToValidate="tboxInput"
    ErrorMessage="Required field"
    Enabled="False"></asp:RequiredFieldValidator>
    
<asp:RegularExpressionValidator 
    ID="revInput"
    runat="server"
    Display="Dynamic"
    CssClass="validation-message"
    ControlToValidate="tboxInput"
    ErrorMessage="Invalid email"
    ValidationExpression="^[a-zA-Z0-9._%+-]+@example\.com$"
    Enabled="False"></asp:RegularExpressionValidator>