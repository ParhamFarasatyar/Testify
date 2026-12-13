<%@ Control Language="C#" CodeBehind="~/Controls/RangeTextBox.ascx.cs" Inherits="EndPoint.WebForm.Controls.RangeTextBox" %>

<asp:TextBox 
    ID="tboxInput"
    runat="server"
    TextMode="Number"></asp:TextBox>
    
<asp:RequiredFieldValidator 
    ID="rfvInput"
    runat="server"
    ErrorMessage="Required field"
    ControlToValidate="tboxInput"
    Display="Dynamic"
    CssClass="validation-message"
    Enabled="False"></asp:RequiredFieldValidator>
    
<asp:RangeValidator 
    ID="rvInput"
    runat="server"
    Display="Dynamic"
    CssClass="validation-message"
    Type="Integer"
    ErrorMessage="Out of range value"
    ControlToValidate="tboxInput"
    Enabled="False"></asp:RangeValidator>