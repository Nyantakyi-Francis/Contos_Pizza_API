# W01 Assignment Notes

## Part 1: ContosoPizza API Evidence

`GET /pizza` returned status code `200 OK` with the two existing module records and my additional record:

```json
[
  {
    "id": 1,
    "name": "Classic Italian",
    "isGlutenFree": false
  },
  {
    "id": 2,
    "name": "Veggie",
    "isGlutenFree": true
  },
  {
    "id": 3,
    "name": "Chicken Alfredo",
    "isGlutenFree": false
  }
]
```

Additional record added:

```json
{
  "id": 3,
  "name": "Chicken Alfredo",
  "isGlutenFree": false
}
```

CRUD request verification:

| Operation | Request | Status Code | Response Body |
| --- | --- | --- | --- |
| GET | `GET /pizza` | `200 OK` | Existing pizzas plus the added `Chicken Alfredo` record |
| POST | `POST /pizza` | `201 Created` | `{"id":4,"name":"BBQ Chicken","isGlutenFree":false}` |
| PUT | `PUT /pizza/4` | `204 No Content` | No body |
| DELETE | `DELETE /pizza/4` | `204 No Content` | No body |

## Part 2: Sales Summary Function

```csharp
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
```

Generated report:

```text
Sales Summary
----------------------------
 Total Sales: $88,512.38

 Details:
  stores\store-1\sales.json: $22,385.32
  stores\store-2\sales.json: $47,219.65
  stores\store-3\sales.json: $18,907.41
```
