using System;
using System.Web.UI;

namespace EndPoint.WebForm.Controls;

[ValidationProperty(nameof(Value))]
public partial class StringTextBox : UserControl
{
    public string Value
    {
        get => tboxInput.Text.Trim();
        set => tboxInput.Text = value ?? string.Empty;
    }

    public string CssClass { get; set; }

    public string Placeholder { get; set; }

    public int MaxLength { get; set; }

    public bool IsRequired
    {
        get => (bool?)ViewState[nameof(IsRequired)] ?? false;
        set => ViewState[nameof(IsRequired)] = value;
    }

    public string RequiredErrorMessage { get; set; }

    public string ValidatorsCssClass { get; set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        tboxInput.CssClass = CssClass ?? string.Empty;
        tboxInput.Attributes["placeholder"] = Placeholder ?? string.Empty;
        tboxInput.MaxLength = MaxLength;
        rfvInput.Enabled = IsRequired;
        rfvInput.ErrorMessage = RequiredErrorMessage ?? string.Empty;
        rfvInput.CssClass = string.IsNullOrWhiteSpace(ValidatorsCssClass) ? "validation-message" : ValidatorsCssClass;
    }
}