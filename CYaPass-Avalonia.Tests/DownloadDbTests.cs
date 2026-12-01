using CYaPass_Avalonia.Models;
using CYaPass_Avalonia.Services;

namespace CYaPass_Avalonia.Tests;

public class DownloadDbTests 
{
    [Fact]
    async public void GetBytesTest()
    {
       var downdb = new DownloadDbService("demoKeys2022", "https://newlibre.com/LibreStore");
       var allBytes = await downdb.GetCyaDb();
       Console.WriteLine($"Returned {allBytes.Length} bytes.");
    }
}
