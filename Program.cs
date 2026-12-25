using PortfolioAnalyzer;

// TODO: Allow loading from a folder (e.g. Directory.GetFiles(folderPath, "*.csv")) or prompt user for filename instead of hardcoding one CSV path
// string filePath = @"C:\YourPathHere"; // for testing, plug path and run.

Console.Write("Enter path to Schwab CSV: ");
string filePath = Console.ReadLine()?.Trim('"') ?? "";

var parser = new CsvParser(); // instantiate parser as parser
var transactions = parser.LoadTransactions(filePath); // store the saved list from LoadTransactions()

Console.WriteLine($"Loaded {transactions.Count} transactions...");
if(transactions.Count == 0)
{
    Console.WriteLine($"No transactions to display. Please check the provided filepath or excel at location: {filePath}");
}
else
{
    foreach (var t in transactions.Take(5)) // 5 for testing, remove to do entire sheet.
    {
        Console.WriteLine($"{t.Date.ToShortDateString()} | {t.Action} | {t.Symbol ?? "N/A"} | {t.Amount:C}");
    }
}