var profile = args.ElementAtOrDefault(1) ?? "console";
var sinks = SinkCatalog.For(profile).Select(type => (ISink)Activator.CreateInstance(type)!).ToArray();
var result = new Pipeline(sinks, new Formatter()).Run(File.ReadLines(args[0]));
Console.WriteLine($"Записано: {result.Written}, пропущено: {result.Skipped}");
