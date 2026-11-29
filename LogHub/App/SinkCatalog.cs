public static class SinkCatalog
{
    public static Type[] For(string profile)
    {
        var types = typeof(ISink).Assembly.GetTypes().Where(t => t.IsClass && !t.IsAbstract && typeof(ISink).IsAssignableFrom(t));
        var selected = types.SingleOrDefault(t => t.Name.Equals(profile + "Sink", StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Неизвестный профиль {profile}");
        return new[] { typeof(MemorySink), selected }.Distinct().ToArray();
    }
}
