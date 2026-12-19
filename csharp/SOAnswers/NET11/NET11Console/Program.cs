using System.Text;
using CsvHelper;

// Console.WriteLine("Hello, World!");

var ms = new MemoryStream();
{
    using var writer = CsvWriter.Create(ms);

    writer.WriteRecords(new Order[] { new() { Id = "1", Price = 100 }, new() { Id = "2", Price = 200 } });
}
var s = Encoding.UTF8.GetString(ms.ToArray());
Console.WriteLine(s);

public class Order
{
    public string Id { get; set; } = "";
    public decimal Price { get; set; }
}

[CsvRecordMap(typeof(Order))]
internal partial class OrderMap
{
    public string Id { get; set; } = "";
    [CsvIgnore]
    public decimal Price { get; set; }
}