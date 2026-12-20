using Nameless.Testing.Tools.IO;

namespace Nameless.IO.FileManager.Physical;

[UnitTest]
public class PhysicalDirectoryTests : IDisposable {
    private readonly TempDirectory _temp = new(nameof(PhysicalDirectoryTests));
    private readonly PhysicalFileManager _manager;

    public PhysicalDirectoryTests() {
        _manager = new PhysicalFileManager(_temp.Path);
    }

    public void Dispose() {
        _temp.Dispose();
    }

    [Fact]
    public void Properties_WithExistingDirectory_ReflectDirectory() {
        // arrange
        var path = _temp.CreateDirectory("folder");

        // act
        var sut = _manager.GetDirectory("folder");

        // assert
        Assert.Multiple(() => {
            Assert.Equal("folder", sut.Name);
            Assert.Equal(path, sut.Path);
            Assert.True(sut.Exists);
        });
    }

    [Fact]
    public void Create_WithMissingDirectory_CreatesDirectory() {
        // arrange
        var sut = _manager.GetDirectory("folder/sub");

        // act
        sut.Create();

        // assert
        Assert.True(SysDirectory.Exists(_temp.Combine("folder", "sub")));
    }

    [Fact]
    public void GetFiles_WithGlob_ReturnsOnlyMatchingFiles() {
        // arrange
        var first = _temp.CreateFile(SysPath.Combine("folder", "a.txt"), "a");
        var second = _temp.CreateFile(SysPath.Combine("folder", "sub", "b.txt"), "b");
        _temp.CreateFile("folder/c.log", "c");
        _temp.CreateFile("outside.txt", "d");
        var sut = _manager.GetDirectory("folder");

        // act
        var result = sut.GetFiles("**/*.txt").Select(file => file.Path).Order();

        // assert
        Assert.Equal([first, second], result);
    }

    [Fact]
    public void GetFiles_WithNoMatches_ReturnsEmpty() {
        // arrange
        _temp.CreateFile("folder/a.log", "a");
        var sut = _manager.GetDirectory("folder");

        // act
        var result = sut.GetFiles("*.txt");

        // assert
        Assert.Empty(result);
    }

    [Fact]
    public void GetFiles_WithNullGlob_ThrowsArgumentNullException() {
        // arrange
        var sut = _manager.GetDirectory("folder");

        // act & assert
        Assert.Throws<ArgumentNullException>(() => sut.GetFiles(null!).ToList());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void GetFiles_WithEmptyOrWhiteSpaceGlob_ThrowsArgumentException(string glob) {
        // arrange
        var sut = _manager.GetDirectory("folder");

        // act & assert
        Assert.Throws<ArgumentException>(() => sut.GetFiles(glob).ToList());
    }

    [Fact]
    public void Delete_WithRecursive_RemovesDirectoryAndContent() {
        // arrange
        var path = _temp.CreateDirectory("folder");
        _temp.CreateFile("folder/sub/a.txt", "a");
        var sut = _manager.GetDirectory("folder");

        // act
        sut.Delete(recursive: true);

        // assert
        Assert.False(SysDirectory.Exists(path));
    }

    [Fact]
    public void Delete_WithoutRecursiveAndNonEmptyDirectory_ThrowsIOException() {
        // arrange
        _temp.CreateFile("folder/a.txt", "a");
        var sut = _manager.GetDirectory("folder");

        // act & assert
        Assert.Throws<IOException>(() => sut.Delete(recursive: false));
    }
}
