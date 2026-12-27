public sealed class ParallelCopyTests : IDisposable
{
    readonly string _root = Path.Combine(Path.GetTempPath(), "ParallelCopyTests_" + Guid.NewGuid().ToString("N"));
    string Src => Path.Combine(_root, "src");
    string Dst => Path.Combine(_root, "dst");

    public ParallelCopyTests() => Directory.CreateDirectory(Src);
    public void Dispose() => Directory.Delete(_root, recursive: true);

    string MakeSource(string rel, string content)
    {
        var path = Path.Combine(Src, rel);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void Copies_every_file_into_nested_folders()
    {
        var copies = Enumerable.Range(0, 200)
            .Select(i => $@"d{i % 7}\sub{i % 3}\f{i}.txt")
            .Select(rel => (MakeSource(rel, rel), Path.Combine(Dst, rel)))
            .ToList();

        Assert.Equal(200, ParallelCopy.Run(copies));
        foreach (var (_, to) in copies)
            Assert.Equal(Path.GetRelativePath(Dst, to), File.ReadAllText(to));
    }

    [Fact]
    public void Writes_case_insensitive_duplicate_destinations_once()
    {
        var a = MakeSource("a.txt", "a");
        var copies = new[] { (a, Path.Combine(Dst, "X.dll")), (a, Path.Combine(Dst, "x.DLL")) };

        Assert.Equal(1, ParallelCopy.Run(copies));
        Assert.Single(Directory.GetFiles(Dst));
    }

    [Fact]
    public void Surfaces_the_underlying_error_not_an_AggregateException()
    {
        var copies = new[] { (Path.Combine(Src, "missing.dll"), Path.Combine(Dst, "missing.dll")) };
        Assert.Throws<FileNotFoundException>(() => ParallelCopy.Run(copies));
    }
}
