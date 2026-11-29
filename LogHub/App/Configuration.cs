using System.Collections.Concurrent;

public interface IConfigService
{
    string? GetValue(string key);
    void SetValue(string key,string value);
}
public class ConfigService : IConfigService
{
    readonly ConcurrentDictionary<string,string> values = new();
    public string? GetValue(string key) => values.GetValueOrDefault(key);
    public void SetValue(string key,string value) => values[key] = value;
}
public sealed class ClassicConfigService : ConfigService
{
    static readonly object Gate = new();
    static ClassicConfigService? instance;
    private ClassicConfigService() {}
    public static ClassicConfigService Instance() { lock(Gate) return instance ??= new(); }
}
public sealed class LazyConfigService : ConfigService
{
    static readonly Lazy<LazyConfigService> Holder = new(() => new());
    private LazyConfigService() {}
    public static LazyConfigService Instance() => Holder.Value;
}
