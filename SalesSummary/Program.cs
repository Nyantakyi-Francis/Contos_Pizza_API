using Newtonsoft.Json;
using System.Globalization;
using System.Text;

var currentDirectory = GetModuleDirectory();
var storesDirectory = Path.Combine(currentDirectory, "stores");
var salesTotalDirectory = Path.Combine(currentDirectory, "salesTotalDir");

Directory.CreateDirectory(salesTotalDirectory);

var salesFiles = FindFiles(storesDirectory).ToList();
var salesTotal = CalculateSalesTotal(salesFiles);

File.WriteAllText(Path.Combine(salesTotalDirectory, "totals.txt"), $"{salesTotal}{Environment.NewLine}");
WriteSalesSummaryReport(salesFiles, Path.Combine(salesTotalDirectory, "sales-summary.txt"));

Console.WriteLine($"Sales total: {salesTotal.ToString("C", CultureInfo.GetCultureInfo("en-US"))}");
Console.WriteLine($"Sales summary written to {Path.Combine(salesTotalDirectory, "sales-summary.txt")}");

static IEnumerable<string> FindFiles(string folderName)
{
    return Directory.EnumerateFiles(folderName, "sales.json", SearchOption.AllDirectories);
}

static double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    var salesTotal = 0.0;

    foreach (var file in salesFiles)
    {
        salesTotal += ReadSalesTotal(file);
    }

    return salesTotal;
}

static double ReadSalesTotal(string file)
{
    var salesJson = File.ReadAllText(file);
    var salesData = JsonConvert.DeserializeObject<SalesTotal>(salesJson);

    return salesData?.Total ?? 0;
}

static string GetModuleDirectory()
{
    var currentDirectory = Directory.GetCurrentDirectory();

    if (Directory.Exists(Path.Combine(currentDirectory, "stores")))
    {
        return currentDirectory;
    }

    string? candidateDirectory = AppContext.BaseDirectory;

    while (candidateDirectory is not null)
    {
        if (Directory.Exists(Path.Combine(candidateDirectory, "stores")))
        {
            return candidateDirectory;
        }

        candidateDirectory = Directory.GetParent(candidateDirectory)?.FullName;
    }

    throw new DirectoryNotFoundException("Could not find the stores directory.");
}

static void WriteSalesSummaryReport(IEnumerable<string> salesFiles, string reportPath)
{
    var reportDirectory = Directory.GetParent(reportPath)?.Parent?.FullName ?? Directory.GetCurrentDirectory();
    var fileTotals = salesFiles
        .Select(file => new
        {
            FileName = Path.GetRelativePath(reportDirectory, file),
            Total = ReadSalesTotal(file)
        })
        .ToList();

    var salesTotal = fileTotals.Sum(file => file.Total);
    var currencyCulture = CultureInfo.GetCultureInfo("en-US");
    var report = new StringBuilder();

    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: {salesTotal.ToString("C", currencyCulture)}");
    report.AppendLine();
    report.AppendLine(" Details:");

    foreach (var file in fileTotals)
    {
        report.AppendLine($"  {file.FileName}: {file.Total.ToString("C", currencyCulture)}");
    }

    File.WriteAllText(reportPath, report.ToString());
}

public record SalesTotal(double Total);
