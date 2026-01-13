using Microsoft.AspNetCore.Components;
using DoddleReport;
using DoddleReport.Writers;

namespace DoddleReport.Blazor.Services
{
    public interface IReportService
    {
        string GenerateHtmlReport<T>(IEnumerable<T> data, string title = null);
        byte[] GenerateExcelReport<T>(IEnumerable<T> data, string title = null);
        string GenerateCsvReport<T>(IEnumerable<T> data, string title = null);
        string GenerateTextReport<T>(IEnumerable<T> data, string title = null);
    }

    public class ReportService : IReportService
    {
        public string GenerateHtmlReport<T>(IEnumerable<T> data, string title = null)
        {
            var report = new Report(data);
            if (!string.IsNullOrEmpty(title))
            {
                report.Title = title;
            }

            var writer = new HtmlReportWriter();
            return writer.WriteToString(report);
        }

        public byte[] GenerateExcelReport<T>(IEnumerable<T> data, string title = null)
        {
            var report = new Report(data);
            if (!string.IsNullOrEmpty(title))
            {
                report.Title = title;
            }

            var writer = new ExcelReportWriter();
            return writer.WriteToBytes(report);
        }

        public string GenerateCsvReport<T>(IEnumerable<T> data, string title = null)
        {
            var report = new Report(data);
            if (!string.IsNullOrEmpty(title))
            {
                report.Title = title;
            }

            var writer = new DelimitedTextReportWriter();
            return writer.WriteToString(report);
        }

        public string GenerateTextReport<T>(IEnumerable<T> data, string title = null)
        {
            var report = new Report(data);
            if (!string.IsNullOrEmpty(title))
            {
                report.Title = title;
            }

            var writer = new DelimitedTextReportWriter() { Delimiter = "\t" };
            return writer.WriteToString(report);
        }
    }
}