using System;
using System.Collections.Generic;
using System.IO;
using System.Text;  // Required for StringBuilder
using Newtonsoft.Json; 

var currentDirectory = Directory.GetCurrentDirectory();
var storesDirectory = Path.Combine(currentDirectory, "stores");

var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");
Directory.CreateDirectory(salesTotalDir);   

var salesFiles = FindFiles(storesDirectory);

var salesTotal = CalculateSalesTotal(salesFiles);

// Write the total sales into a file
File.AppendAllText(Path.Combine(salesTotalDir, "totals.txt"), $"{salesTotal}{Environment.NewLine}");

// Generate and write the sales summary report
GenerateSalesSummary(salesFiles, salesTotal);

IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();

    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);

    foreach (var file in foundFiles)
    {
        var extension = Path.GetExtension(file);
        if (extension == ".json")
        {
            salesFiles.Add(file);
        }
    }

    return salesFiles;
}

double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;
    
    // Loop over each file path in salesFiles
    foreach (var file in salesFiles)
    {      
        // Read the contents of the file
        string salesJson = File.ReadAllText(file);
    
        // Parse the contents as JSON
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
    
        // Add the amount found in the Total field to the salesTotal variable
        salesTotal += data?.Total ?? 0;
    }
    
    return salesTotal;
}

void GenerateSalesSummary(IEnumerable<string> salesFiles, double totalSales)
{
    var summaryFilePath = Path.Combine(salesTotalDir, "sales_summary.txt");

    var summaryContent = new StringBuilder();
    summaryContent.AppendLine("Sales Summary");
    summaryContent.AppendLine("----------------------------");
    summaryContent.AppendLine($"Total Sales: ${totalSales:N2}");  // Format the total sales with commas and 2 decimal places

    summaryContent.AppendLine("\nDetails:");

    foreach (var file in salesFiles)
    {
        string salesJson = File.ReadAllText(file);
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
        if (data != null)
        {
            summaryContent.AppendLine($"  {Path.GetFileName(file)}: ${data.Total:N2}");
        }
    }

    File.WriteAllText(summaryFilePath, summaryContent.ToString());  // Create or overwrite the summary file
}

record SalesData(double Total);
