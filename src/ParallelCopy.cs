using System.Runtime.ExceptionServices;

static class ParallelCopy
{
    // Backing up ~20k install files is dominated by per-file wait (on-close antivirus scanning),
    // not disk bandwidth, so a few concurrent copies are several times faster than one.
    // Destinations are de-duplicated case-insensitively so two workers never write the same file.
    public static int Run(IEnumerable<(string From, string To)> copies, int maxWorkers = 8)
    {
        var unique = copies
            .DistinctBy(c => Path.GetFullPath(c.To), StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var dir in unique.Select(c => Path.GetDirectoryName(c.To)!).Distinct(StringComparer.OrdinalIgnoreCase))
            Directory.CreateDirectory(dir);

        var options = new ParallelOptions { MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount, 1, maxWorkers) };
        try
        {
            Parallel.ForEach(unique, options, c => File.Copy(c.From, c.To, overwrite: true));
        }
        catch (AggregateException ex)
        {
            // Surface the first real error (it names the file), as the serial loop did.
            ExceptionDispatchInfo.Capture(ex.InnerExceptions[0]).Throw();
        }
        return unique.Count;
    }
}
