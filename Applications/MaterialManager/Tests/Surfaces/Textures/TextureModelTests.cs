using System.Globalization;

using HomagConnect.Base.Contracts.AdditionalData;
using HomagConnect.Base.Contracts.Extensions;
using HomagConnect.Base.Extensions;
using HomagConnect.Base.TestBase.Attributes;
using HomagConnect.MaterialManager.Contracts.Surfaces.Textures;

using Shouldly;

namespace HomagConnect.MaterialManager.Tests.Surfaces.Textures;

/// <summary>
/// Unit tests for texture assets and localization.
/// </summary>
[TestClass]
[TestCategory("DeploymentTests.MaterialManager")]
[TestCategory("DeploymentTests.MaterialManager.Textures")]
public class TextureModelTests
{
    /// <summary />
    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Tests that texture asset URIs are correctly built with version tags and traced.
    /// </summary>
    [TestMethod]
    [UnitTest("MaterialManager.Textures")]
    public void Texture_BuildsVersionedAssetUris_And_Traces()
    {
        // Arrange
        const string baseUrl = "https://materialmanager.homag.cloud/cdn/textures/{subscriptionId}";
        var texture = new Texture
        {
            Id = "egger:u999_st7",
            Catalog = "egger",
            DecorCode = "U999",
            Embossing = "ST7",
            Name = "EGGER U999 ST7",
            ExternalId = "egger:u999_st7",
            ModifiedAt = new DateTime(2025, 02, 20, 14, 27, 34)
        };

        var versionTag = texture.ModifiedAt.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);
        var relativePath = $"/{texture.Catalog}/{texture.DecorCode}_{texture.Embossing}_v{versionTag}";

        // Act
        texture.AdditionalData =
        [
            new AdditionalDataImage
            {
                Name = texture.Name,
                Category = nameof(AdditionalDataCategory.Thumbnail),
                DownloadUri = new Uri($"{baseUrl}{relativePath}.png")
            },
            new AdditionalDataSurfaceTexture
            {
                Name = texture.Name,
                Category = nameof(AdditionalDataCategory.Roomle),
                DownloadUri = new Uri($"{baseUrl}{relativePath}.rml")
            }
        ];

        texture.Trace();

        // Assert
        var thumbnail = texture.AdditionalData.OfType<AdditionalDataImage>().FirstOrDefault();
        var rml = texture.AdditionalData.OfType<AdditionalDataSurfaceTexture>().FirstOrDefault();

        thumbnail.ShouldNotBeNull("because thumbnail additional data should be present");
        thumbnail.DownloadUri!.AbsoluteUri.ShouldContain(versionTag, customMessage: "because thumbnail URL should include version tag");
        thumbnail.DownloadUri!.AbsoluteUri.ShouldEndWith(".png", Case.Insensitive, "because thumbnail should point to a PNG file");

        rml.ShouldNotBeNull("because Roomle surface texture additional data should be present");
        rml.DownloadUri!.AbsoluteUri.ShouldContain(versionTag, customMessage: "because Roomle URL should include version tag");
        rml.DownloadUri!.AbsoluteUri.ShouldEndWith(".rml", Case.Insensitive, "because Roomle URL should point to a RML file");

        // Attach trace file for inspection
        TestContext.AddResultFile(texture.TraceToFile(texture.Name).FullName);
    }

    /// <summary>
    /// Tests that additional data type enum display names are correctly localized.
    /// </summary>
    [TestMethod]
    [UnitTest("MaterialManager.Textures")]
    public void Texture_EnumDisplayName_Localized_DE()
    {
        // Act
        var germanDisplayNames = EnumExtensions.GetDisplayNames<AdditionalDataType>(new CultureInfo("de-DE"));

        // Assert
        // ReSharper disable once StringLiteralTypo
        germanDisplayNames[AdditionalDataType.SurfaceTexture].ShouldBe("Oberflächentextur");
    }
}
