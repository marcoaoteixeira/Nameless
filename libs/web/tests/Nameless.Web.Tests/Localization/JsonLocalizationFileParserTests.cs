using System.Text;

namespace Nameless.Web.Localization;

[UnitTest]
public class JsonLocalizationFileParserTests {
    private const string FileName = "pt-BR.json";

    private static Stream ToStream(string content, bool bom = false) {
        var bytes = Encoding.UTF8.GetBytes(content);

        return new MemoryStream(bom ? [.. Encoding.UTF8.Preamble, .. bytes] : bytes);
    }

    [Fact]
    public void Parse_WhenValid_ThenReturnsTextsBySectionAndKey() {
        // arrange
        const string Json = """{ "A": { "Hello": "Olá", "Bye": "Tchau" }, "B": { "Hello": "Oi" } }""";

        // act
        var actual = JsonLocalizationFileParser.Parse(ToStream(Json), FileName);

        // assert
        Assert.Multiple(
            () => Assert.Equal("Olá", actual["A"]["Hello"]),
            () => Assert.Equal("Tchau", actual["A"]["Bye"]),
            () => Assert.Equal("Oi", actual["B"]["Hello"])
        );
    }

    [Theory]
    [InlineData("{}", 0)]
    [InlineData("""{ "A": {} }""", 1)]
    public void Parse_WhenEmptyObjects_ThenSucceeds(string json, int sections) {
        // act
        var actual = JsonLocalizationFileParser.Parse(ToStream(json), FileName);

        // assert
        Assert.Equal(sections, actual.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("""{ "A": { "k": "v" """)]
    [InlineData("""[ { "A": { "k": "v" } } ]""")]
    [InlineData("""{ "A": "text" }""")]
    [InlineData("""{ "A": { "k": 1 } }""")]
    [InlineData("""{ "A": { "k": null } }""")]
    [InlineData("""{ "A": { "k": { "deep": "v" } } }""")]
    [InlineData("""{ "A": { "k": "v" }, "A": { "j": "w" } }""")]
    [InlineData("""{ "A": { "k": "v", "k": "w" } }""")]
    [InlineData("""{ "A": { "k": "v" /* comment */ } }""")]
    [InlineData("""{ "A": { "k": "v", } }""")]
    public void Parse_WhenInvalid_ThenThrowsNamingTheFile(string json) {
        // act
        var exception = Assert.Throws<InvalidDataException>(() => JsonLocalizationFileParser.Parse(ToStream(json), FileName));

        // assert
        Assert.Contains(FileName, exception.Message);
    }

    [Fact]
    public void Parse_WhenUtf8Bom_ThenSucceeds() {
        // act
        var actual = JsonLocalizationFileParser.Parse(ToStream("""{ "A": { "k": "v" } }""", bom: true), FileName);

        // assert
        Assert.Equal("v", actual["A"]["k"]);
    }

    [Fact]
    public void Parse_WhenTextIsEmpty_ThenKeepsIt() {
        // act
        var actual = JsonLocalizationFileParser.Parse(ToStream("""{ "A": { "k": "" } }"""), FileName);

        // assert
        Assert.Equal(string.Empty, actual["A"]["k"]);
    }

    [Fact]
    public void Parse_WhenKeysDifferOnlyByCase_ThenBothAreKept() {
        // act
        var actual = JsonLocalizationFileParser.Parse(ToStream("""{ "A": { "key": "lower", "Key": "upper" } }"""), FileName);

        // assert
        Assert.Multiple(
            () => Assert.Equal("lower", actual["A"]["key"]),
            () => Assert.Equal("upper", actual["A"]["Key"])
        );
    }
}
