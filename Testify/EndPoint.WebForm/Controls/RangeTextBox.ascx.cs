using System;
using System.Web.UI;

namespace EndPoint.WebForm.Controls;

[ValidationProperty(nameof(Value))]
public partial class RangeTextBox : UserControl
{
    public int Value
    {
        get
        {
            if (int.TryParse(tboxInput.Text.Trim(), out var value))
                return value;
            return 0;
        }
        set => tboxInput.Text = value.ToString();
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

    public bool UseRange
    {
        get => (bool?)ViewState[nameof(UseRange)] ?? false;
        set => ViewState[nameof(UseRange)] = value;
    }

    public string RangeErrorMessage { get; set; }

    public string RangeMinValue { get; set; }

    public string RangeMaxValue { get; set; }

    public string ValidatorsCssClass { get; set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        ConfigureTextBox();
        ConfigureRequiredValidator();
        ConfigureRangeValidator();
    }

    private void ConfigureRangeValidator()
    {
        rvInput.Enabled = UseRange;
        rvInput.ErrorMessage = RangeErrorMessage ?? string.Empty;
        rvInput.MinimumValue = RangeMinValue ?? "0";
        rvInput.MaximumValue = RangeMaxValue ?? "100";
        rvInput.CssClass = string.IsNullOrWhiteSpace(ValidatorsCssClass) ? "validation-message" : ValidatorsCssClass;
    }

    private void ConfigureRequiredValidator()
    {
        rfvInput.Enabled = IsRequired;
        rfvInput.CssClass = string.IsNullOrWhiteSpace(ValidatorsCssClass) ? "validation-message" : ValidatorsCssClass;
        rfvInput.ErrorMessage = RequiredErrorMessage ?? string.Empty;
    }

    private void ConfigureTextBox()
    {
        tboxInput.Attributes["placeholder"] = Placeholder ?? string.Empty;
        tboxInput.CssClass = CssClass ?? string.Empty;
        tboxInput.MaxLength = MaxLength;
    }
}