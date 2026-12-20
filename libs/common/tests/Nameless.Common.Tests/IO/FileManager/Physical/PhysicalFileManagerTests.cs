using Nameless.Testing.Tools.IO;

namespace Nameless.IO.FileManager.Physical;

[UnitTest]
public class PhysicalFileManagerTests : IDisposable {
    private readonly TempDirectory _temp = new(nameof(PhysicalFileManagerTests));

    public void Dispose() {
        _temp.Dispose();
    }

    // ─── Constructor ────────────────────────────────────────────────────────

    [Fact]
    public void Constructor_WithAbsolutePath_SetsRoot() {
        // act
        var sut = new PhysicalFileManager(_temp.Path);

        // assert
        Assert.Equal(_temp.Path, sut.Root);
    }

    [Fact]
    public void Constructor_WithTrailingSlash_RemovesTrailingSlash() {
        // act
        var sut = new PhysicalFileManager(_temp.Path + SysPath.DirectorySeparatorChar);

        // assert
        Assert.Equal(_temp.Path, sut.Root);
    }

    [Fact]
    public void Constructor_WithAltDirectorySeparator_NormalizesRoot() {
        // arrange
        var root = _temp.Path.Replace(SysPath.DirectorySeparatorChar, SysPath.AltDirectorySeparatorChar);

        // act
        var sut = new PhysicalFileManager(root);

        // assert
        Assert.Equal(_temp.Path, sut.Root);
    }

    [Fact]
    public void Constructor_WithNull_ThrowsArgumentNullException() {
        // act & assert
        Assert.Throws<ArgumentNullException>(() => new PhysicalFileManager(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("relative/path")]
    public void Constructor_WithEmptyWhiteSpaceOrRelativePath_ThrowsArgumentException(string root) {
        // act & assert
        Assert.Throws<ArgumentException>(() => new PhysicalFileManager(root));
    }

    // ─── GetFullPath ────────────────────────────────────────────────────────

    [Fact]
    public void GetFullPath_WithRelativePath_ReturnsPathUnderRoot() {
        // arrange
        var sut = new PhysicalFileManager(_temp.Path);

        // act
        var result = sut.GetFullPath("folder/file.txt");

        // assert
        Assert.Equal(_temp.Combine("folder", "file.txt"), result);
    }

    [Fact]
    public void GetFullPath_WithTraversalThatStaysInsideRoot_ReturnsResolvedPath() {
        // arrange
        var sut = new PhysicalFileManager(_temp.Path);

        // act
        var result = sut.GetFullPath("folder/../file.txt");

        // assert
        Assert.Equal(_temp.Combine("file.txt"), result);
    }

    [Fact]
    public void GetFullPath_WithVolumeRoot_ReturnsPathUnderVolume() {
        // arrange
        var root = SysPath.GetPathRoot(_temp.Path)!;
        var sut = new PhysicalFileManager(root);

        // act
        var result = sut.GetFullPath("file.txt");

        // assert
        Assert.Equal(SysPath.Combine(root, "file.txt"), result);
    }

    [Fact]
    public void GetFullPath_WithNull_ThrowsArgumentNullException() {
        // arrange
        var sut = new PhysicalFileManager(_temp.Path);

        // act & assert
        Assert.Throws<ArgumentNullException>(() => sut.GetFullPath(null!));
    }

    [Theory]
    [InlineData("../file.txt")]
    [InlineData("folder/../../file.txt")]
    [InlineData("file\0.txt")]
    public void GetFullPath_WithEscapingPathOrInvalidChars_ThrowsArgumentException(string relativePath) {
        // arrange
        var sut = new PhysicalFileManager(_temp.Path);

        // act & assert
        Assert.Throws<ArgumentException>(() => sut.GetFullPath(relativePath));
    }

    [Fact]
    public void GetFullPath_WithRootedPath_ThrowsArgumentException() {
        // arrange
        var sut = new PhysicalFileManager(_temp.Path);

        // act & assert
        Assert.Throws<ArgumentException>(() => sut.GetFullPath(_temp.Combine("file.txt")));
    }

    // ─── GetFile / GetDirectory ─────────────────────────────────────────────

    [Fact]
    public void GetFile_WithExistingFile_ReturnsFile() {
        // arrange
        var path = _temp.CreateFile(SysPath.Combine("folder", "file.txt"), "content");
        var sut = new PhysicalFileManager(_temp.Path);

        // act
        var result = sut.GetFile("folder/file.txt");

        // assert
        Assert.Multiple(() => {
            Assert.IsType<PhysicalFile>(result);
            Assert.Equal(path, result.Path);
            Assert.True(result.Exists);
        });
    }

    [Fact]
    public void GetFile_WithMissingFile_ReturnsNonExistingFile() {
        // arrange
        var sut = new PhysicalFileManager(_temp.Path);

        // act
        var result = sut.GetFile("missing.txt");

        // assert
        Assert.False(result.Exists);
    }

    [Fact]
    public void GetFile_WithEscapingPath_ThrowsArgumentException() {
        // arrange
        var sut = new PhysicalFileManager(_temp.Path);

        // act & assert
        Assert.Throws<ArgumentException>(() => sut.GetFile("../file.txt"));
    }

    [Fact]
    public void GetDirectory_WithExistingDirectory_ReturnsDirectory() {
        // arrange
        var path = _temp.CreateDirectory("folder");
        var sut = new PhysicalFileManager(_temp.Path);

        // act
        var result = sut.GetDirectory("folder");

        // assert
        Assert.Multiple(() => {
            Assert.IsType<PhysicalDirectory>(result);
            Assert.Equal(path, result.Path);
            Assert.True(result.Exists);
        });
    }

    [Fact]
    public void GetDirectory_WithEscapingPath_ThrowsArgumentException() {
        // arrange
        var sut = new PhysicalFileManager(_temp.Path);

        // act & assert
        Assert.Throws<ArgumentException>(() => sut.GetDirectory("../folder"));
    }
}
