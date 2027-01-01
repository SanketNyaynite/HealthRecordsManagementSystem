
using UglyToad.PdfPig;
using System.Text;

namespace HealthRecordsManagementSystem.Services;

public class PdfExtractionService
{
    public string ExtractText(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("PDF file not found.");

        var text = new StringBuilder();

        using var document = PdfDocument.Open(filePath);

        foreach (var page in document.GetPages())
        {
            text.AppendLine($"--- Page {page.Number} ---");
            text.AppendLine(page.Text);
        }

        return text.ToString();
    }
}
