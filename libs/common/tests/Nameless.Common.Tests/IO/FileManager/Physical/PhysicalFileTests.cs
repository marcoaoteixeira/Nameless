using Nameless.Testing.Tools.IO;

namespace Nameless.IO.FileManager.Physical;

[UnitTest]
public class PhysicalFileTests : IDisposable {
    private readonly TempDirectory _temp = new(nameof(PhysicalFileTests));
    private readonly PhysicalFileManager _manager;

    public PhysicalFileTests() {
        _manager = new PhysicalFileManager(_temp.Path);
    }

    public void Dispose() {
        _temp.Dispose();
    }

    [Fact]
    public void Properties_WithExistingFile_ReflectFile() {
        // arrange
        var path = _temp.CreateFile("file.txt", "content");

        // act
        var sut = _manager.GetFile("file.txt");

        // assert
        Assert.Multiple(() => {
            Assert.Equal("file.txt", sut.Name);
            Assert.Equal(path, sut.Path);
            Assert.True(sut.Exists);
            Assert.Equal(new FileInfo(path).Length, sut.Length);
            Assert.Equal(SysFile.GetLastWriteTimeUtc(path), sut.LastWriteTime.UtcDateTime);
        });
    }

    [Fact]
    public void Open_WithExistingFile_ReturnsReadableStream() {
        // arrange
        _temp.CreateFile("file.txt", "content");
        var sut = _manager.GetFile("file.txt");

        // act
        using var stream = sut.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
        using var reader = new StreamReader(stream);

        // assert
        Assert.Equal("content", reader.ReadToEnd());
    }

    [Fact]
    public void Delete_WithExistingFile_RemovesFile() {
        // arrange
        var path = _temp.CreateFile("file.txt", "content");
        var sut = _manager.GetFile("file.txt");

        // act
        sut.Delete();

        // assert
        Assert.False(SysFile.Exists(path));
    }

    [Fact]
    public void Copy_ToNewPath_CopiesFileAndKeepsSource() {
        // arrange
        var source = _temp.CreateFile("file.txt", "content");
        var sut = _manager.GetFile("file.txt");

        // act
        var result = sut.Copy("copy.txt", overwrite: false);

        // assert
        Assert.Multiple(() => {
            Assert.Equal(_temp.Combine("copy.txt"), result.Path);
            Assert.Equal("content", SysFile.ReadAllText(result.Path));
            Assert.True(SysFile.Exists(source));
        });
    }

    [Fact]
    public void Copy_ToExistingPathWithoutOverwrite_ThrowsIOException() {
        // arrange
        _temp.CreateFile("file.txt", "content");
        _temp.CreateFile("copy.txt", "other");
        var sut = _manager.GetFile("file.txt");

        // act & assert
        Assert.Throws<IOException>(() => sut.Copy("copy.txt", overwrite: false));
    }

    [Fact]
    public void Copy_ToExistingPathWithOverwrite_ReplacesFile() {
        // arrange
        _temp.CreateFile("file.txt", "content");
        var destination = _temp.CreateFile("copy.txt", "other");
        var sut = _manager.GetFile("file.txt");

        // act
        sut.Copy("copy.txt", overwrite: true);

        // assert
        Assert.Equal("content", SysFile.ReadAllText(destination));
    }

    [Fact]
    public void Copy_ToPathOutsideRoot_ThrowsArgumentException() {
        // arrange
        _temp.CreateFile("file.txt", "content");
        var sut = _manager.GetFile("file.txt");

        // act & assert
        Assert.Throws<ArgumentException>(() => sut.Copy("../copy.txt", overwrite: false));
    }

    [Fact]
    public void Move_ToNewPath_MovesFile() {
        // arrange
        var source = _temp.CreateFile("file.txt", "content");
        var sut = _manager.GetFile("file.txt");

        // act
        var result = sut.Move("moved.txt", overwrite: false);

        // assert
        Assert.Multiple(() => {
            Assert.Equal(_temp.Combine("moved.txt"), result.Path);
            Assert.True(result.Exists);
            Assert.False(SysFile.Exists(source));
        });
    }

    [Fact]
    public void Move_ToExistingPathWithOverwrite_ReplacesFile() {
        // arrange
        _temp.CreateFile("file.txt", "content");
        var destination = _temp.CreateFile("moved.txt", "other");
        var sut = _manager.GetFile("file.txt");

        // act
        sut.Move("moved.txt", overwrite: true);

        // assert
        Assert.Equal("content", SysFile.ReadAllText(destination));
    }

    [Fact]
    public void Move_ToPathOutsideRoot_ThrowsArgumentException() {
        // arrange
        _temp.CreateFile("file.txt", "content");
        var sut = _manager.GetFile("file.txt");

        // act & assert
        Assert.Throws<ArgumentException>(() => sut.Move("../moved.txt", overwrite: false));
    }
}
