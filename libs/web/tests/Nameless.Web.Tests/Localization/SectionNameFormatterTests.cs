using Nameless.Web.Localization.Fixtures;

namespace Nameless.Web.Localization;

[UnitTest]
public class SectionNameFormatterTests {
    private const string Ns = "Nameless.Web.Localization.Fixtures";

    public static TheoryData<Type, string> Cases => new() {
        { typeof(Counter), $"{Ns}.Counter" },
        { typeof(Counter.Internals), $"{Ns}.Counter.Internals" },
        { typeof(Counter<string>), $"{Ns}.Counter<string>" },
        { typeof(Map<string, int>), $"{Ns}.Map<string, int>" },
        { typeof(Outer<int>.Inner), $"{Ns}.Outer<int>.Inner" },
        { typeof(Outer<int>.Inner<string, bool>), $"{Ns}.Outer<int>.Inner<string, bool>" },
        { typeof(Plain.Inner<int>), $"{Ns}.Plain.Inner<int>" },
        { typeof(Counter<User>), $"{Ns}.Counter<{Ns}.User>" },
        { typeof(Counter<List<int>>), $"{Ns}.Counter<System.Collections.Generic.List<int>>" },
        { typeof(Counter<int?>), $"{Ns}.Counter<int?>" },
        { typeof(Counter<int[]>), $"{Ns}.Counter<int[]>" },
        { typeof(Counter<int[,]>), $"{Ns}.Counter<int[,]>" },
        { typeof(Counter<int[][,]>), $"{Ns}.Counter<int[][,]>" },
        { typeof(Counter<(int, string)>), $"{Ns}.Counter<System.ValueTuple<int, string>>" },
        { typeof(Counter<>), $"{Ns}.Counter<T>" },
        { typeof(GlobalFixture), "GlobalFixture" },
        { typeof(string), "string" },
        { typeof(nint), "nint" }
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Format_ReturnsCSharpStyleFullName(Type type, string expected) {
        // act
        var actual = SectionNameFormatter.Format(type);

        // assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Format_WhenTypeIsPointer_ThrowsArgumentException() {
        // act & assert
        Assert.Throws<ArgumentException>(() => SectionNameFormatter.Format(typeof(int).MakePointerType()));
    }

    [Fact]
    public void Format_WhenTypeIsNull_ThrowsArgumentNullException() {
        // act & assert
        Assert.Throws<ArgumentNullException>(() => SectionNameFormatter.Format(null!));
    }
}
