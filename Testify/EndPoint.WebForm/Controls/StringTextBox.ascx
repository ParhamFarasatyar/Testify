<%@ Control Language="C#" CodeBehind="~/Controls/StringTextBox.ascx.cs" Inherits="EndPoint.WebForm.Controls.StringTextBox" %>

<asp:TextBox ID="tboxInput" runat="server"></asp:TextBox>

<asp:RequiredFieldValidator 
    ID="rfvInput"
    runat="server"
    Display="Dynamic"
    CssClass="validation-message"
    ErrorMessage="Required field"
    ControlToValidate="tboxInput"
    Enabled="False"></asp:RequiredFieldValidator>