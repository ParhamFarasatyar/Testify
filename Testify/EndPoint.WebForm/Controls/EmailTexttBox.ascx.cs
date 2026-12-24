using System;
using System.Web.UI;

namespace EndPoint.WebForm.Controls;

[ValidationProperty(nameof(Value))]
public partial class EmailTexttBox : UserControl
{
    public string Value
    {
        get => tboxInput.Text?.Trim().ToLowerInvariant();
        set => tboxInput.Text = value;
    }

    public string Placeholder { get; set; }

    public string CssClass { get; set; }

    public int MaxLength { get; set; }

    public bool IsRequired
    {
        get => (bool?)ViewState[nameof(IsRequired)] ?? false;
        set => ViewState[nameof(IsRequired)] = value;
    }

    public string RequiredErrorMessage { get; set; }

    public bool UseRegex
    {
        get => (bool?)ViewState[nameof(UseRegex)] ?? false;
        set => ViewState[nameof(UseRegex)] = value;
    }

    public string RegexErrorMessage { get; set; }

    public string ValidatorsCssClass { get; set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        ConfigureTextBox();
        ConfigureRequiredValidator();
        ConfigureRegexValidator();
    }

    private void ConfigureRegexValidator()
    {
        revInput.Enabled = UseRegex;
        revInput.ErrorMessage = RegexErrorMessage ?? string.Empty;
        revInput.CssClass = string.IsNullOrWhiteSpace(ValidatorsCssClass) ? "validation-message" : ValidatorsCssClass;
    }

    private void ConfigureRequiredValidator()
    {
        rfvInput.Enabled = IsRequired;
        rfvInput.ErrorMessage = RequiredErrorMessage ?? string.Empty;
        rfvInput.CssClass = string.IsNullOrWhiteSpace(ValidatorsCssClass) ? "validation-message" : ValidatorsCssClass;
    }

    private void ConfigureTextBox()
    {
        tboxInput.Attributes["placeholder"] = Placeholder ?? string.Empty;
        tboxInput.CssClass = CssClass ?? string.Empty;
        tboxInput.MaxLength = MaxLength;
    }
}