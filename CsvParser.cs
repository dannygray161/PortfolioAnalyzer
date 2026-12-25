namespace PortfolioAnalyzer
{
    public class CsvParser
    {
        public List<Transaction> LoadTransactions(string filePath)
        {
            var transactions = new List<Transaction>(); // empty start

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath)) // bail out if path is blank or file missing
            {
                Console.WriteLine($"Please provide a valid File Path. Access to {filePath} provided is unavailable.");
                return transactions; // returns empty list
            }
            var lines = File.ReadAllLines(filePath);
            bool headerFound = false; // flag to look for header

            // loop through
            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();
                if (!string.IsNullOrWhiteSpace(trimmedLine)) // skip blank lines
                {
                    if (headerFound == false) // still above/on the header row
                    {

                        // look for the header trigger
                        if (trimmedLine.StartsWith("Date"))
                        {
                            headerFound = true; // flip switch so future rows get parsed
                        }
                        continue; // skip banner rows and the header row itself

                    }
                    if (trimmedLine.StartsWith("Transactions Total")) // hit the footer row
                    {
                        break; // stop looping completely
                    }

                    var columns = ParseCsvLine(trimmedLine);
                    if (columns.Count < 8) // skip incomplete/malformed rows
                    {
                        continue;
                    }

                    // Clean column 0 (handles "12/18/2026 as of 12/17/2026")
                    var dateText = columns[0].Trim();
                    if (dateText.Contains(" as of "))
                    {
                        dateText = dateText.Split(" as of ")[0].Trim(); // keep only the date before " as of "
                    }
                    // NOTE: assumes valid date text; swap to DateTime.TryParse if weird/malformed date rows ever appear
                    var parsedDate = DateTime.Parse(dateText); // convert text to real DateTime

                    // Clean column 2 (optional Symbol — blank on MoneyLink Transfer / Bank Interest)
                    var symbolText = columns[2].Trim();
                    string? symbol = string.IsNullOrWhiteSpace(symbolText) ? null : symbolText; // null if blank, else keep ticker
                    // TODO: Need to populate MoneyLink or BankTransfer. Maybe just 'External Account Credit'

                    var transaction = new Transaction // build one Transaction object from the 8 columns
                    {
                        Date = parsedDate,
                        Action = columns[1].Trim(),
                        Symbol = symbol,
                        Description = columns[3].Trim(),
                        Quantity = CleanDecimal(columns[4]), // nullable decimal (can stay null)
                        Price = CleanDecimal(columns[5]), // nullable decimal (can stay null)
                        FeesAndComm = CleanDecimal(columns[6]) ?? 0m, // default to 0 if null
                        Amount = CleanDecimal(columns[7]) ?? 0m // default to 0 if null
                    };

                    transactions.Add(transaction); // add finished row to list

                }
            }
            return transactions; // hand filled list back to caller
        }

        #region Helper Methods 
        // START HELPERS CODE: 

        /// <summary>
        /// Splits a CSV line into columns, ignoring commas inside double quotes (e.g., "$3,043.00").
        /// </summary>
        private List<string> ParseCsvLine(string line)
        {
            var columns = new List<string>();
            var current = ""; // buffer for storage later
            bool insideQuotes = false;

            // begin parsing
            foreach (char c in line) // line = string = no break needed
            {
                if (c.Equals('"'))
                {
                    insideQuotes = !insideQuotes; // flip flag open/closed when hitting quotation
                }
                else if (c.Equals(',') && insideQuotes == false)
                {
                    columns.Add(current); // save built up column string to columns
                    current = ""; // clear temp storage
                }
                else
                {
                    current += c; // add normal char to temp storage 
                }
            }

            columns.Add(current); // save string to columns
            return columns;
        }

        /// <summary>
        /// Cleans currency formatting ($, commas, spaces) and parses text to a nullable decimal, converting accounting negatives like ($3,043.00) to -3043.00.
        /// </summary>
        private decimal? CleanDecimal(string rawText)
        {
            var cleanText = rawText.Trim();
            if (string.IsNullOrEmpty(cleanText))
            {
                return null;
            }
            cleanText = cleanText.Replace("$", "").Replace(",", "").Replace(" ", ""); // strip formatting chars

            // handle negatives, expressed as (value) instead of -value [IE: (30) vs -30]
            // NOTE: assumes numeric value after stripping formatting; swap to decimal.TryParse if non-numeric strings (e.g. "--", "N/A") ever show up
            if (cleanText.StartsWith("(") && cleanText.EndsWith(")"))
            {
                cleanText = cleanText.Replace("(", "").Replace(")", ""); // strip parenthesis
                decimal number = Convert.ToDecimal(cleanText); // convert to decimal for math accurracy
                return number * -1;
            }
            else
            {
                decimal number = Convert.ToDecimal(cleanText); // positive numbers
                return number;
            }
        }

        #endregion
    }

}




