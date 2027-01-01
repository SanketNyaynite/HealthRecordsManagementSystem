
using System.Globalization;
using System.Text.RegularExpressions;

namespace HealthRecordsManagementSystem.Services;

public class ParsedLabResult
{
    public string TestName { get; set; } = "";
    public decimal ResultValue { get; set; }
    public string Unit { get; set; } = "";
    public decimal? ReferenceMin { get; set; }
    public decimal? ReferenceMax { get; set; }
    public string ReferenceText { get; set; } = "";
    public string Flag { get; set; } = "";
    public bool NeedsReview { get; set; } = true;
    public bool IsSelected { get; set; } = true;
}

public class LabResultParser
{
    private static readonly string[] TestNames =
    {
        "Carbon Dioxide, Total",
        "LDL Chol Calc (NIH)",
        "BUN/Creatinine Ratio",
        "Alkaline Phosphatase",
        "Bilirubin, Total",
        "Protein, Total",
        "Globulin, Total",
        "Cholesterol, Total",
        "HDL Cholesterol",
        "VLDL Cholesterol Cal",
        "Triglycerides",
        "Creatinine",
        "Glucose",
        "BUN",
        "eGFR",
        "Sodium",
        "Potassium",
        "Chloride",
        "Calcium",
        "Albumin",
        "AST (SGOT)",
        "ALT (SGPT)",
        "WBC",
        "RBC",
        "Hemoglobin",
        "Hematocrit",
        "MCV",
        "MCH",
        "MCHC",
        "RDW",
        "Platelets",
        "TSH"
    };

    public List<ParsedLabResult> Parse(string text)
    {
        var results = new List<ParsedLabResult>();

        var names = TestNames
            .OrderByDescending(x => x.Length)
            .Select(Regex.Escape);

        var namePattern = string.Join("|", names);

        var matches = Regex.Matches(
            text,
            namePattern,
            RegexOptions.IgnoreCase);

        for (int i = 0; i < matches.Count; i++)
        {
            var current = matches[i];

            int start = current.Index + current.Length;

            int end = i + 1 < matches.Count
                ? matches[i + 1].Index
                : text.Length;

            string segment = text[start..end].Trim();

            var resultMatch = Regex.Match(
                segment,
                @"^\s*(?:01)?\s*(?<value>[<>]?\d+(?:\.\d+)?)\s*(?<flag>High|Low)?\s*(?<unit>[a-zA-Zµμ%/0-9.]+)?",
                RegexOptions.IgnoreCase);

            if (!resultMatch.Success)
                continue;

            string valueText = resultMatch.Groups["value"].Value;

            if (valueText.StartsWith("<") ||
                valueText.StartsWith(">"))
                continue;

            if (!decimal.TryParse(
                valueText,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal value))
                continue;

            string remaining = segment[resultMatch.Length..];

            var rangeMatch = Regex.Match(
                remaining,
                @"(?<range>[<>]?\s*\d+(?:\.\d+)?(?:\s*[-–]\s*\d+(?:\.\d+)?)?)\s*$");

            decimal? min = null;
            decimal? max = null;
            string referenceText = "";

            if (rangeMatch.Success)
            {
                referenceText = rangeMatch.Groups["range"].Value.Trim();

                var numbers = Regex.Matches(
                    referenceText,
                    @"\d+(?:\.\d+)?");

                if (referenceText.Contains('-') ||
                    referenceText.Contains('–'))
                {
                    if (numbers.Count == 2)
                    {
                        min = decimal.Parse(
                            numbers[0].Value,
                            CultureInfo.InvariantCulture);

                        max = decimal.Parse(
                            numbers[1].Value,
                            CultureInfo.InvariantCulture);
                    }
                }
                else if (referenceText.StartsWith(">"))
                {
                    min = decimal.Parse(
                        numbers[0].Value,
                        CultureInfo.InvariantCulture);
                }
                else if (referenceText.StartsWith("<"))
                {
                    max = decimal.Parse(
                        numbers[0].Value,
                        CultureInfo.InvariantCulture);
                }
            }

            results.Add(new ParsedLabResult
            {
                TestName = current.Value,
                ResultValue = value,
                Unit = resultMatch.Groups["unit"].Value.Trim(),
                ReferenceMin = min,
                ReferenceMax = max,
                ReferenceText = referenceText,
                Flag = resultMatch.Groups["flag"].Value,
                NeedsReview = true
            });
        }

        return results;
    }
}
