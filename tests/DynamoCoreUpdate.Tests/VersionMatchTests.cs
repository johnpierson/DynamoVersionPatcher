public class VersionMatchTests
{
    [Theory]
    [InlineData("3.6.2.11575", "3.6.2.11575")]
    [InlineData("3.6.2.11575", "3.6.2")]
    [InlineData("3.6.2.11575", "3")]
    [InlineData("2.1.0.7500", "2.1")]
    [InlineData("4.1.0.4550_20260401T0353", "4.1.0.4550")]
    public void Matches_whole_leading_components(string version, string requested) =>
        Assert.True(VersionMatch.Matches(version, requested));

    [Theory]
    [InlineData("3.6.20.100", "3.6.2")]
    [InlineData("2.19.3.6394", "2.1")]
    [InlineData("3.6.2.11575", "3.6.2.1157")]
    [InlineData("3.6.2", "3.6.2.11575")]
    public void Rejects_partial_components(string version, string requested) =>
        Assert.False(VersionMatch.Matches(version, requested));

    // --version 3.6.2 against the newest-first stable list used to pick 3.6.20.
    [Fact]
    public void Picks_the_requested_patch_from_a_newest_first_list()
    {
        string[] stable = ["3.6.20.100", "3.6.2.11575", "3.6.1.9900"];
        Assert.Equal("3.6.2.11575", stable.First(v => VersionMatch.Matches(v, "3.6.2")));
    }
}
