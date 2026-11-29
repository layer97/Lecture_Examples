using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
[TestClass]
public class ConfigTests
{
    [TestMethod] public void ClassicWriter() => ClassicConfigService.Instance().SetValue("mode","file");
    [TestMethod, Ignore("После ClassicWriter статический объект сохраняет mode=file")]
    public void ClassicReader() => Assert.IsNull(ClassicConfigService.Instance().GetValue("mode"));
    [TestMethod] public void LazySharesState()
    {
        LazyConfigService.Instance().SetValue("mode","file");
        Assert.AreEqual("file",LazyConfigService.Instance().GetValue("mode"));
    }
    [TestMethod] public void ProvidersIsolate()
    {
        var services = new ServiceCollection().AddSingleton<IConfigService,ConfigService>();
        using var a = services.BuildServiceProvider();
        using var b = services.BuildServiceProvider();
        a.GetRequiredService<IConfigService>().SetValue("mode","file");
        Assert.AreEqual("file",a.GetRequiredService<IConfigService>().GetValue("mode"));
        Assert.IsNull(b.GetRequiredService<IConfigService>().GetValue("mode"));
    }
}
