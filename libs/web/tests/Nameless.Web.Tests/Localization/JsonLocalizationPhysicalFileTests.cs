using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Nameless.Web.Fakes;

namespace Nameless.Web.Localization;

[IntegrationTest]
public class JsonLocalizationPhysicalFileTests {
    [Fact]
    public async Task Reload_WhenFileIsEditedOnDisk_ThenNewTextIsReturned() {
        // arrange
        var root = SysPath.Combine(SysPath.GetTempPath(), $"{Guid.CreateVersion7():N}");
        var file = SysPath.Combine(root, "loc", "en-US.json");
        SysDirectory.CreateDirectory(SysPath.GetDirectoryName(file)!);
        await SysFile.WriteAllTextAsync(file, LocalizationFile.Of("S", ("Hello", "Before")), TestContext.Current.CancellationToken);

        var provider = new PhysicalFileProvider(root);
        var store = new JsonLocalizationStore(
            provider,
            Options.Create(new JsonLocalizationOptions()),
            TimeProvider.System,
            new ListLogger<JsonLocalizationStore>(),
            TimeSpan.FromMilliseconds(20)
        );

        try {
            // act
            await SysFile.WriteAllTextAsync(file, LocalizationFile.Of("S", ("Hello", "After")), TestContext.Current.CancellationToken);

            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (store.GetSection("en-US", "S")?["Hello"] != "After" && DateTime.UtcNow < deadline) {
                await Task.Delay(50, TestContext.Current.CancellationToken);
            }

            // assert
            Assert.Equal("After", store.GetSection("en-US", "S")?["Hello"]);
        }
        finally {
            store.Dispose();
            provider.Dispose();
            SysDirectory.Delete(root, recursive: true);
        }
    }
}
