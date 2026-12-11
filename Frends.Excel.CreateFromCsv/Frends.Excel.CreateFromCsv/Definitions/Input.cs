using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Frends.Excel.CreateFromCsv.Attributes;
using Frends.Excel.CreateFromCsv.Helpers;

namespace Frends.Excel.CreateFromCsv.Definitions;

/// <summary>
/// Essential parameters.
/// </summary>
public class Input
{
    /// <summary>
    /// CSV files and worksheet names to include in the workbook. Provide one entry to create a workbook with a single sheet.
    /// </summary>
    /// <example>[{"SourcePath":"C:/workdir/data.csv","SheetName":"Data","Delimiter":";"}]</example>
    [Required]
    [MinLength(1)]
    public SheetData[] Sheets { get; set; } = [];

    /// <summary>
    /// Name of the file to write to.
    /// </summary>
    /// <example>MyNewData</example>
    [DefaultValue("")]
    [Required(ErrorMessage = "{0} is required and cannot be empty.")]
    [ValidExtension([".xlsx"], true)]
    public string DestinationFileName { get; set; } = string.Empty;

    /// <summary>
    /// Path to the folder where the file will be saved.
    /// </summary>
    /// <example>C:/results</example>
    [DefaultValue("")]
    [Required(ErrorMessage = "{0} is required and cannot be empty.")]
    public string DestinationDirectory { get; set; } = string.Empty;
}
