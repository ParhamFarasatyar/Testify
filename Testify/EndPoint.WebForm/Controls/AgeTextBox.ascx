<%@ Control Language="C#" CodeBehind="AgeTextBox.ascx.cs" Inherits="EndPoint.WebForm.Controls.AgeTextBox" %>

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