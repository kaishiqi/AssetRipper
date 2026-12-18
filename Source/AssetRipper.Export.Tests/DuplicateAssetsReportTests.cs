using AssetRipper.Export.Configuration;
using AssetRipper.Export.UnityProjects.Diagnostics;
using AssetRipper.IO.Files;

namespace AssetRipper.Export.Tests;

internal class DuplicateAssetsReportTests
{
	private const string TextureDirectory = "/output/ExportedProject/Assets/Texture2D";
	private const string ReportPath = "/output/AuxiliaryFiles/duplicate-assets.json";

	[Test]
	public async Task NumberedCopyNextToBaseAssetIsReported()
	{
		VirtualFileSystem fileSystem = new();
		fileSystem.Directory.Create(TextureDirectory);
		fileSystem.File.WriteAllText(TextureDirectory + "/icon.png", "abc");
		fileSystem.File.WriteAllText(TextureDirectory + "/icon_0.png", "abcd");
		fileSystem.File.WriteAllText(TextureDirectory + "/other_5.png", "unrelated");

		DuplicateAssetsReport.Write(CreateSettings(), fileSystem);

		string json = fileSystem.File.ReadAllText(ReportPath);
			await Assert.That(json).Contains("\"TotalPairCount\": 1");
			await Assert.That(json).Contains("Assets/Texture2D/icon.png");
			await Assert.That(json).Contains("Assets/Texture2D/icon_0.png");
			await Assert.That(json).DoesNotContain("other_5.png");
	}

	[Test]
	public async Task EmptyProjectWritesEmptyReport()
	{
		VirtualFileSystem fileSystem = new();
		fileSystem.Directory.Create(TextureDirectory);

		DuplicateAssetsReport.Write(CreateSettings(), fileSystem);

		await Assert.That(fileSystem.File.ReadAllText(ReportPath)).Contains("\"TotalPairCount\": 0");
	}

	private static FullConfiguration CreateSettings()
	{
		FullConfiguration settings = new();
		settings.ExportRootPath = "/output";
		return settings;
	}
}
