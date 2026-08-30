using System.IO;

using Curio.Wire;

using Xunit;

namespace Cursorial.Tests.CLI.Wire;

public class StdinFeedTests
{
    private static IReadOnlyList<string> Read(string text) =>
        StdinFeed.ReadLines(new StringReader(text));

    [Fact]
    public void SplitsLines()
    {
        Assert.Equal(["main", "develop", "feature/x"], Read("main\ndevelop\nfeature/x\n"));
    }

    [Fact]
    public void DropsTrailingBlankLines()
    {
        // A piped feed ends in a newline; a trailing blank must not surface as a spurious item.
        Assert.Equal(["a", "b"], Read("a\nb\n\n\n"));
    }

    [Fact]
    public void PreservesInteriorBlankLines()
    {
        Assert.Equal(["a", "", "b"], Read("a\n\nb\n"));
    }

    [Fact]
    public void EmptyInputYieldsEmptyList()
    {
        Assert.Empty(Read(""));
        Assert.Empty(Read("\n\n"));
    }

    [Fact]
    public void FinalLineWithoutNewline()
    {
        Assert.Equal(["only"], Read("only"));
    }
}
