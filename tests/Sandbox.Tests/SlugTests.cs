namespace Sandbox.Tests;

public class SlugTests
{
    [Theory]
    [InlineData("", "")]
    [InlineData("   ", "")]
    [InlineData("Hello, World!", "hello-world")]
    [InlineData("--a__b--", "a-b")]
    [InlineData("  Hello   \t  World  ", "hello-world")]
    [InlineData("Café Ünïcode", "café-ünïcode")]
    [InlineData("ÄÖ 日本語", "äö-日本語")]
    [InlineData("Version 2.0", "version-2-0")]
    public void Slugify_ReturnsExpected(string input, string expected)
    {
        Assert.Equal(expected, Slug.Slugify(input));
    }
}
