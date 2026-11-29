using Microsoft.VisualStudio.TestTools.UnitTesting;
[TestClass]
public class PipelineTests
{
    const string Clf = """192.0.2.7 - - [12/Nov/2026:10:15:03 +0300] "GET / HTTP/1.1" 200 -""";
    [TestMethod] public void CommonHasNoAgent() => Assert.IsNull(Parser.Parse(Clf)!.UserAgent);
    [TestMethod] public void CombinedKeepsAgent() => Assert.AreEqual("Demo Browser", Parser.Parse(Clf + " \"-\" \"Demo Browser\"")!.UserAgent);
    [TestMethod] public void InvalidDate() => Assert.IsNull(Parser.Parse(Clf.Replace("Nov","XXX")));
    [TestMethod] public void BrokenRequest() => Assert.IsNull(Parser.Parse(Clf.Replace("GET / HTTP/1.1\"", "GET")));
    [TestMethod] public void LegacyPreservesPipe() => Assert.AreEqual("one|two",Parser.Parse("2026-11-12|Info|one|two")!.Message);
    [TestMethod] public void FiltersAndCounts()
    {
        var a = new MemorySink(); var b = new MemorySink();
        var stats = new Pipeline([a,b],new Formatter()).Run([Clf, "bad", Clf.Replace("200","500")], "Error");
        Assert.AreEqual((1,2),stats);
        CollectionAssert.AreEqual(a.Lines,b.Lines);
        Assert.AreEqual(1,a.Lines.Count);
    }
}
