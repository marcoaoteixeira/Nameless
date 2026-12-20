namespace Nameless.IO;

[UnitTest]
public class PathInfoTests {
    private static readonly string RootedPath = SysPath.Combine(SysPath.GetTempPath(), "folder", "file.txt");

    [Fact]
    public void Constructor_WithRootedPath_StoresValue() {
        // act
        var sut = new PathInfo(RootedPath);

        // assert
        Assert.Equal(RootedPath, sut.Value);
    }

    [Fact]
    public void Constructor_WithRootedPathThatDoesNotExist_DoesNotThrow() {
        // arrange
        var path = SysPath.Combine(SysPath.GetTempPath(), Guid.NewGuid().ToString("N"));

        // act
        var sut = new PathInfo(path);

        // assert
        Assert.Equal(path, sut.Value);
    }

    [Fact]
    public void Constructor_WithAltDirectorySeparator_NormalizesToDirectorySeparator() {
        // arrange
        var path = RootedPath.Replace(SysPath.DirectorySeparatorChar, SysPath.AltDirectorySeparatorChar);

        // act
        var sut = new PathInfo(path);

        // assert
        Assert.Equal(RootedPath, sut.Value);
    }

    [Fact]
    public void Constructor_WithNull_ThrowsArgumentNullException() {
        // act & assert
        Assert.Throws<ArgumentNullException>(() => new PathInfo(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyOrWhiteSpace_ThrowsArgumentException(string path) {
        // act & assert
        Assert.Throws<ArgumentException>(() => new PathInfo(path));
    }

    [Theory]
    [InlineData("file.txt")]
    [InlineData("folder/file.txt")]
    [InlineData("./folder")]
    [InlineData("../folder")]
    public void Constructor_WithRelativePath_ThrowsArgumentException(string path) {
        // act & assert
        Assert.Throws<ArgumentException>(() => new PathInfo(path));
    }

    [Fact]
    public void Constructor_WithInvalidChars_ThrowsArgumentException() {
        // arrange
        var path = RootedPath + '\0';

        // act & assert
        Assert.Throws<ArgumentException>(() => new PathInfo(path));
    }

    [Fact]
    public void ImplicitConversion_ToString_ReturnsValue() {
        // arrange
        var sut = new PathInfo(RootedPath);

        // act
        string result = sut;

        // assert
        Assert.Equal(RootedPath, result);
    }

    [Fact]
    public void ToString_ReturnsValue() {
        // arrange
        var sut = new PathInfo(RootedPath);

        // act
        var result = sut.ToString();

        // assert
        Assert.Equal(RootedPath, result);
    }

    [Fact]
    public void Exists_WhenPathPointsToExistingFile_ReturnsTrue() {
        // arrange
        var sut = new PathInfo(SysPath.GetTempFileName());

        // act
        var result = sut.Exists;

        // assert
        Assert.True(result);
    }

    [Fact]
    public void Exists_WhenPathPointsToNonExistingFile_ReturnsFalse() {
        // arrange
        var file = SysPath.GetTempFileName();
        var sut = new PathInfo(file);

        SysFile.Delete(file);

        // act
        var result = sut.Exists;

        // assert
        Assert.False(result);
    }

    [Fact]
    public void Exists_WhenPathPointsToExistingDirectory_ReturnsTrue() {
        // arrange
        var path = SysPath.Combine(SysPath.GetTempPath(), $"{Guid.CreateVersion7():N}");
        var temp = SysDirectory.CreateDirectory(path);
        var sut = new PathInfo(temp.FullName);

        // act
        var result = sut.Exists;

        // assert
        Assert.True(result);
    }

    [Fact]
    public void Exists_WhenPathPointsToNonExistingDirectory_ReturnsFalse() {
        // arrange
        var file = SysPath.GetTempFileName();
        var sut = new PathInfo(file);

        SysFile.Delete(file);

        // act
        var result = sut.Exists;

        // assert
        Assert.False(result);
    }
}
