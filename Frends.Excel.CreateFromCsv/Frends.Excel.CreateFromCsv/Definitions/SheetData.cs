using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Frends.Excel.CreateFromCsv.Attributes;
using Frends.Excel.CreateFromCsv.Helpers;

namespace Frends.Excel.CreateFromCsv.Definitions;

/// <summary>
/// CSV data and worksheet settings.
/// </summary>
public class SheetData
{
    /// <summary>
    /// Path to the .csv file.
    /// </summary>
    /// <example>C:/workdir/data.csv</example>
    [DisplayFormat(DataFormatString = "Text")]
    [DefaultValue("")]
    [ExistingFilePath]
    [Required(ErrorMessage = "{0} is required and cannot be empty.")]
    [ValidExtension(["csv"])]
    public string SourcePath { get; set; } = string.Empty;

    /// <summary>
    /// Name of the sheet to write to.
    /// </summary>
    /// <example>Data</example>
    [DefaultValue("")]
    [Required(ErrorMessage = "{0} is required and cannot be empty.")]
    public string SheetName { get; set; } = string.Empty;

    /// <summary>
    /// Delimiter used in the CSV file.
    /// </summary>
    /// <example>;</example>
    [DefaultValue(";")]
    [Required(ErrorMessage = "{0} is required and cannot be empty.")]
    public string Delimiter { get; set; } = ";";
}
