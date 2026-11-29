using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

var settings = JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(args.ElementAtOrDefault(1) ?? "appsettings.json"))!;
var config = new ConfigService();
foreach (var pair in settings) config.SetValue(pair.Key,pair.Value);
var services = new ServiceCollection();
services.AddSingleton<IConfigService>(config);
foreach (var type in SinkCatalog.For(settings["profile"])) services.AddSingleton(typeof(ISink),type);
services.AddSingleton<Formatter>();
services.AddTransient<Pipeline>();
services.AddTransient<Application>();
using var provider = services.BuildServiceProvider();
provider.GetRequiredService<Application>().Run(args[0]);

public class Application(Pipeline pipeline, IConfigService config)
{
    public void Run(string path)
    {
        var stats = pipeline.Run(File.ReadLines(path), config.GetValue("minSeverity") ?? "Info", config.GetValue("format") ?? "plain");
        Console.WriteLine($"Записано: {stats.Written}, пропущено: {stats.Skipped}");
    }
}
