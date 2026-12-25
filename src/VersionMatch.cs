static class VersionMatch
{
    // A requested version matches only on whole components:
    // "3.6.2" matches "3.6.2.11575" and "3.6.2.11575_20260401T0353", but not "3.6.20.100".
    public static bool Matches(string version, string requested) =>
        version.Equals(requested, StringComparison.OrdinalIgnoreCase)
        || version.StartsWith(requested + ".", StringComparison.OrdinalIgnoreCase)
        || version.StartsWith(requested + "_", StringComparison.OrdinalIgnoreCase);
}
