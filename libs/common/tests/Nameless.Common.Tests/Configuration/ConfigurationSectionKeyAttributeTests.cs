namespace Nameless.Configuration;

[UnitTest]
public class ConfigurationSectionKeyAttributeTests {
    // ─── GetSectionName<T>() ─────────────────────────────────────────────────

    [Fact]
    public void GetSectionNameGeneric_TypeWithAttribute_ReturnsAttributeSpecifiedName() {
        // act
        var name = ConfigurationSectionKeyAttribute.GetSectionKey<TypeWithAttribute>();

        // assert
        Assert.Equal("Custom", name);
    }

    [Fact]
    public void GetSectionNameGeneric_TypeWithoutAttribute_ReturnsTypeName() {
        // act
        var name = ConfigurationSectionKeyAttribute.GetSectionKey<TypeWithoutAttribute>();

        // assert
        Assert.Equal(nameof(TypeWithoutAttribute), name);
    }

    // ─── GetSectionName(Type) ────────────────────────────────────────────────

    [Fact]
    public void GetSectionName_TypeWithAttribute_ReturnsAttributeSpecifiedName() {
        // act
        var name = ConfigurationSectionKeyAttribute.GetSectionKey(typeof(TypeWithAttribute));

        // assert
        Assert.Equal("Custom", name);
    }

    [Fact]
    public void GetSectionName_TypeWithoutAttribute_ReturnsTypeName() {
        // act
        var name = ConfigurationSectionKeyAttribute.GetSectionKey(typeof(TypeWithoutAttribute));

        // assert
        Assert.Equal(nameof(TypeWithoutAttribute), name);
    }

    // ─── Constructor validation ───────────────────────────────────────────────

    [Fact]
    public void Constructor_WithNullName_Throws() {
        // act & assert
        Assert.ThrowsAny<Exception>(() => new ConfigurationSectionKeyAttribute(null!));
    }

    [Fact]
    public void Constructor_WithWhitespaceName_Throws() {
        // act & assert
        Assert.ThrowsAny<Exception>(() => new ConfigurationSectionKeyAttribute("   "));
    }

    // ─── test doubles ─────────────────────────────────────────────────────────

    [ConfigurationSectionKey("Custom")]
    private sealed class TypeWithAttribute { }

    private sealed class TypeWithoutAttribute { }
}
