using HomagConnect.Base.TestBase.Attributes;
using HomagConnect.MaterialManager.Samples.Read.Materials;

using Shouldly;

namespace HomagConnect.MaterialManager.Tests.Read.Materials;

/// <summary />
[TestClass]
[TestCategory("DeploymentTests.MaterialManager")]
[TestCategory("DeploymentTests.MaterialManager.Material.Read.Results")]
public class MaterialManagerReadMaterialsResultTest : MaterialManagerTestBase
{
    /// <summary />
    [TestMethod]
    public async Task GetMaterials_GetResult_NoException()
    {
        var materialManager = GetMaterialManagerClient();

        var result = await MaterialManagerReadMaterialResultsSamples.Materials_GetMaterials(materialManager.Material.Boards);

        result.ShouldNotBeNull();
    }

    /// <summary />
    [TestMethod]
    public async Task GetMaterialsWithSkip_GetResult_NoException()
    {
        var materialManager = GetMaterialManagerClient();

        var result = await MaterialManagerReadMaterialResultsSamples.Materials_GetMaterialsWithSkip(materialManager.Material.Boards);

        result.ShouldNotBeNull();
    }

    /// <summary />
    [TestMethod]
    public async Task GetMaterialsChangedSince_GetResult_NoException()
    {
        var materialManager = GetMaterialManagerClient();

        var result = await MaterialManagerReadMaterialResultsSamples.Materials_GetMaterialsChangedSince(materialManager.Material.Boards);

        result.ShouldNotBeNull();
    }

    /// <summary />
    [TestMethod]
    public async Task GetMaterialsByMaterialCodes_GetResult_NoException()
    {
        var materialManager = GetMaterialManagerClient();
        var materialCodes = await GetMaterialCodes();

        var result = await MaterialManagerReadMaterialResultsSamples.Materials_GetMaterialsByMaterialCodes(materialManager.Material.Boards, materialCodes);

        result.ShouldNotBeNull();
    }

    /// <summary />
    [TestMethod]
    [TemporaryDisabledOnServer(2026, 12, 30, "DF-Material")]
    public async Task GetBoardMaterials_GetResult_NoException()
    {
        var materialManager = GetMaterialManagerClient();

        var result = await MaterialManagerReadMaterialResultsSamples.Materials_GetBoardMaterials(materialManager.Material.Boards);

        result.ShouldNotBeNull();
    }

    /// <summary />
    [TestMethod]
    [TemporaryDisabledOnServer(2026, 12, 30, "DF-Material")]
    public async Task GetBoardMaterialsIncludingDetails_GetResult_NoException()
    {
        var materialManager = GetMaterialManagerClient();

        var result = await MaterialManagerReadMaterialResultsSamples.Materials_GetBoardMaterialsIncludingDetails(materialManager.Material.Boards);

        result.ShouldNotBeNull();
    }

    /// <summary />
    [TestMethod]
    [TemporaryDisabledOnServer(2026, 12, 30, "DF-Material")]
    public async Task GetBoardMaterialsByMaterialCodes_GetResult_NoException()
    {
        var materialManager = GetMaterialManagerClient();
        var materialCodes = await GetMaterialCodes();

        var result = await MaterialManagerReadMaterialResultsSamples.Materials_GetBoardMaterialsByMaterialCodes(materialManager.Material.Boards, materialCodes);

        result.ShouldNotBeNull();
    }

    /// <summary />
    [TestMethod]
    [TemporaryDisabledOnServer(2026, 12, 30, "DF-Material")]
    public async Task GetBoardMaterialsByMaterialCodesIncludingDetails_GetResult_NoException()
    {
        var materialManager = GetMaterialManagerClient();
        var materialCodes = await GetMaterialCodes();

        var result = await MaterialManagerReadMaterialResultsSamples.Materials_GetBoardMaterialsByMaterialCodesIncludingDetails(materialManager.Material.Boards, materialCodes);

        result.ShouldNotBeNull();
    }

    private async Task<List<string>> GetMaterialCodes()
    {
        var materialManager = GetMaterialManagerClient();
        var materials = await materialManager.Material.Boards.GetMaterials(2);

        var codes = materials?.Select(m => m.Code).Where(c => !string.IsNullOrWhiteSpace(c)).ToList() ?? [];

        if (codes.Count == 0)
        {
            Assert.Inconclusive("No materials available to test material code lookups.");
        }

        return codes;
    }
}
