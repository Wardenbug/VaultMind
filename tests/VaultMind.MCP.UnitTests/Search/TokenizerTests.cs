using VaultMind.MCP.Search;

namespace VaultMind.MCP.UnitTests.Search;

public class TokenizerTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Tokenize_EmptyOrWhitespace_ReturnsEmptyList(string input)
    {
        // Act
        var result = Tokenizer.Tokenize(input);
        // Assert
        Assert.Empty(result);
    }


    [Fact]
    public void Tokenize_UppercaseText_ReturnsLowercaseTokens()
    {
        var input = "Test TEST tesT";

        var result = Tokenizer.Tokenize(input);

        Assert.Equal(["test", "test", "test"], result);
    }

    [Fact]
    public void Tokenize_WordsWithPunctuation_RemovesPunctuation()
    {
        var input = "first,second!. **middle** C# and ?";

        var result = Tokenizer.Tokenize(input);

        Assert.Equal(["first", "second", "middle", "c", "and"], result);
    }

    [Fact]
    public void Tokenize_TextWithNewLines_SplitsByLine()
    {
        var input = "first\nsecond";

        var result = Tokenizer.Tokenize(input);

        Assert.Equal(["first", "second"], result);
    }


    [Fact]
    public void Tokenize_HyphenatedWord_ReturnsSeparateTokens()
    {
        var input = "left-right";

        var result = Tokenizer.Tokenize(input);

        Assert.Equal(["left", "right"], result);
    }


    [Fact]
    public void Tokenize_HyphenSurroundedBySpace_ReturnsSplittedTokens()
    {
        var input = "left - right";

        var result = Tokenizer.Tokenize(input);

        Assert.Equal(["left", "right"], result);
    }

    [Fact]
    public void Tokenize_Wikilink_ReturnsPlainTokens()
    {
        var input = "[[Wikilink]]";

        var result = Tokenizer.Tokenize(input);

        Assert.Equal(["wikilink"], result);
    }

    [Fact]
    public void Tokenize_WikilinkWithHeading_ReturnsSeparateTokens()
    {
        var input = "[[Wikilink#Heading]]";

        var result = Tokenizer.Tokenize(input);

        Assert.Equal(["wikilink", "heading"], result);
    }
}
