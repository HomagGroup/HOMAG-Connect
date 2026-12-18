using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;

using HomagConnect.Base.Client;
using HomagConnect.Base.Contracts;
using HomagConnect.Base.Contracts.Enumerations;
using HomagConnect.Base.Contracts.Extensions;
using HomagConnect.Base.Extensions;
using HomagConnect.Base.Services;
using HomagConnect.MaterialManager.Contracts.Common;
using HomagConnect.MaterialManager.Contracts.Material.Boards;
using HomagConnect.MaterialManager.Contracts.Material.Boards.Interfaces;
using HomagConnect.MaterialManager.Contracts.Request;
using HomagConnect.MaterialManager.Contracts.Statistics;
using HomagConnect.MaterialManager.Contracts.Update;

using Newtonsoft.Json;

using Material = HomagConnect.MaterialManager.Contracts.Material.Boards.Material;

namespace HomagConnect.MaterialManager.Client;

/// <summary>
/// materialManager Client for boards
/// </summary>
public class MaterialManagerClientMaterialBoards : ServiceBase, IMaterialManagerClientMaterialBoards
{
    #region Catalog

    /// <inheritdoc />
    public async Task<IEnumerable<BoardType>?> GetBoardTypesFromCatalog(int take = 100000, int skip = 0, string[]? manufacturers = null,
        string? decorCode = null, string? embossingTop = null, string? embossingBottom = null)
    {
        var uri = CatalogHelpers.BuildCatalogQuery(_BaseRoute, take, skip, manufacturers, decorCode, embossingTop, embossingBottom);

        var result = await RequestEnumerable<BoardType>(uri);

        return result ?? [];
    }

    #endregion

    private static void ValidateInventoryProperties(ImportInventoryRequest data)
    {
        if (data.Materials == null)
        {
            throw new ValidationException("Materials must not be null.");
        }

        if (data.Instances == null)
        {
            throw new ValidationException("Instances must not be null.");
        }

        if (data.Allocations == null)
        {
            throw new ValidationException("Allocations must not be null.");
        }

        var index = 0;
        foreach (var material in data.Materials)
        {
            if (material == null)
            {
                throw new ValidationException($"Materials[{index}] must not be null.");
            }

            // Import maps only these fields; sparse material records are not type-creation requests.
            foreach (var name in new[]
                     {
                         nameof(BoardType.BoardCode), nameof(BoardType.MaterialCode), nameof(BoardType.Thickness),
                         nameof(BoardType.Length), nameof(BoardType.Width), nameof(BoardType.Density),
                         nameof(BoardType.Costs), nameof(BoardType.DecorCode), nameof(BoardType.Barcode),
                         nameof(BoardType.MaterialParameterForOptimization), nameof(BoardType.BoardParameterForOptimization),
                         nameof(BoardType.TotalQuantityAvailableWarningLimit), nameof(BoardType.DecorName)
                     })
            {
                var value = typeof(BoardType).GetProperty(name)!.GetValue(material);
                if (name != nameof(BoardType.BoardCode) && (value == null || value is string { Length: 0 }))
                {
                    continue;
                }

                ValidateInventoryProperty(material, name, $"Materials[{index}].{name}");
            }

            index++;
        }

        index = 0;
        foreach (var instance in data.Instances)
        {
            if (instance?.BoardType == null)
            {
                throw new ValidationException($"Instances[{index}].BoardType must not be null.");
            }

            ValidateInventoryProperty(instance.BoardType, nameof(BoardType.BoardCode), $"Instances[{index}].BoardType.BoardCode");
            index++;
        }

        index = 0;
        foreach (var allocation in data.Allocations)
        {
            if (allocation == null)
            {
                throw new ValidationException($"Allocations[{index}] must not be null.");
            }

            ValidateInventoryProperty(allocation, nameof(BoardTypeAllocation.BoardCode), $"Allocations[{index}].BoardCode");
            ValidateInventoryProperty(allocation, nameof(BoardTypeAllocation.Name), $"Allocations[{index}].Name");
            index++;
        }
    }

    private static void ValidateInventoryProperty(object target, string member, string path)
    {
        var value = target.GetType().GetProperty(member)!.GetValue(target);
        var results = new List<ValidationResult>();
        if (!PropertyValidation.TryValidateProperty(value, new ValidationContext(target) { MemberName = member }, results))
        {
            throw new ValidationException($"{path}: " + string.Join("; ", results.Select(result => result.ErrorMessage)));
        }
    }

    #region Constants

    private const string _BaseRoute = "api/materialManager/materials/boards";
    private const string _BoardTypeAllocationsRoute = _BaseRoute + "/allocations";
    private const string _BaseStatisticsRoute = "api/materialManager/statistics";
    private const string _MaterialCode = "materialCode";
    private const string _BoardCode = "boardCode";
    private const string _IncludingDetails = "includingDetails";
    private const string _GatewayMaterialRoutePrefix = "api/gw/materials";
    private const string _ImportInventoryRoute = _GatewayMaterialRoutePrefix + "/storage/importInventory";
    private const string _AvailibilityCheckRoute = _GatewayMaterialRoutePrefix + "/storage/availabilityCheck";
    private const string _GatewayDeleteRoute = _GatewayMaterialRoutePrefix + "/storage/boardTypes";
    private const string _ExternalSystemId = "externalSystemId";
    private const string _AllocationNameParameter = "allocationName";
    private const string _SearchParameter = "search";
    private const string _BoardMaterialsRoute = "boardMaterials";

    #endregion

    #region Import

    /// <inheritdoc />
    public async Task<ImportInventoryResponse> ImportInventory(ImportInventoryRequest data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        ValidateInventoryProperties(data);

        var payload = JsonConvert.SerializeObject(data, SerializerSettings.Default);
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await PostObject(new Uri(_ImportInventoryRoute, UriKind.Relative), content);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<ImportInventoryResponse>(responseContent, SerializerSettings.Default);

        if (result != null)
        {
            return result;
        }

        throw new Exception($"The returned object is not of type {nameof(ImportInventoryRequest)}");
    }

    /// <inheritdoc />
    public async Task<ImportStateResponse> GetImportState(string correlationId)
    {
        var url = $"{_ImportInventoryRoute}/{Uri.EscapeDataString(correlationId)}";
        return await RequestObject<ImportStateResponse>(new Uri(url, UriKind.Relative)) ?? new ImportStateResponse();
    }

    /// <inheritdoc />
    public async Task UpdateServiceAvailabilityCheck(string serviceName, Dictionary<string, string> details = null)
    {
        var url = $"{_AvailibilityCheckRoute}?serviceName={Uri.EscapeDataString(serviceName)}";

        if (details != null)
        {
            var payload = JsonConvert.SerializeObject(details, SerializerSettings.Default);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            await PostObject(new Uri(url, UriKind.Relative), content);
        }
        else
        {
            await PostObject(new Uri(url, UriKind.Relative));
        }
    }

    #endregion

    #region Update

    /// <inheritdoc />
    public async Task<BoardType> UpdateBoardType(string boardCode, MaterialManagerUpdateBoardType boardTypeUpdate)
    {
        if (boardTypeUpdate == null)
        {
            throw new ArgumentNullException(nameof(boardTypeUpdate));
        }

        ValidateRequiredProperties(boardTypeUpdate, recursive: true);

        var (uri, json) = UpdateHelpers.PrepareUpdatePayload(_BaseRoute, _BoardCode, boardCode, boardTypeUpdate);

        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await PatchObject(uri, content);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<BoardType>(responseContent, SerializerSettings.Default);

        if (result != null)
        {
            return result;
        }

        throw new Exception($"The returned object is not of type {nameof(BoardType)}");
    }

    /// <inheritdoc />
    public async Task<BoardType> UpdateBoardType(string boardTypeCode, MaterialManagerUpdateBoardType boardTypeUpdate, FileReference[] fileReferences)
    {
        if (boardTypeUpdate == null)
        {
            throw new ArgumentNullException(nameof(boardTypeUpdate));
        }

        ValidateRequiredProperties(boardTypeUpdate, recursive: true);

        var (uri, json) = UpdateHelpers.PrepareKeyedUpdatePayload(_BaseRoute, boardTypeCode, boardTypeUpdate);

        return await UpdateHelpers.SendMultipartPatchAsync<BoardType>(request => SendRequestAsync(request), uri, json, fileReferences, nameof(boardTypeUpdate)).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeAllocation>?> UpdateBoardTypeAllocation(string allocationName, BoardTypeAllocationUpdate boardTypeAllocationUpdate)
    {
        if (string.IsNullOrWhiteSpace(allocationName))
        {
            throw new ArgumentException("Allocation name must not be null or empty.", nameof(allocationName));
        }

        if (boardTypeAllocationUpdate == null)
        {
            throw new ArgumentNullException(nameof(boardTypeAllocationUpdate));
        }

        if (string.IsNullOrWhiteSpace(boardTypeAllocationUpdate.Name))
        {
            throw new ArgumentException("The allocation update must have a valid Name.", nameof(boardTypeAllocationUpdate));
        }

        ValidateRequiredProperties(boardTypeAllocationUpdate);

        var url = $"{_BoardTypeAllocationsRoute}/{Uri.EscapeDataString(allocationName)}";

        var payload = JsonConvert.SerializeObject(boardTypeAllocationUpdate, SerializerSettings.Default);
        var content = new StringContent(payload, Encoding.UTF8, "application/json");

        var response = await PatchObject(new Uri(url, UriKind.Relative), content);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<IEnumerable<BoardTypeAllocation>>(responseContent, SerializerSettings.Default);

        return result;
    }

    /// <inheritdoc />
    public async Task<BoardType> PatchBoardType(string boardCode, PatchBuilder<BoardType> patchData)
    {
        if (string.IsNullOrWhiteSpace(boardCode))
        {
            throw new ArgumentException("Board code must not be null or empty.", nameof(boardCode));
        }

        if (patchData == null)
        {
            throw new ArgumentNullException(nameof(patchData));
        }

        var url = $"{_BaseRoute}/{Uri.EscapeDataString(boardCode)}";

        var content = new StringContent(
            JsonConvert.SerializeObject(patchData.Build(), Formatting.None),
            Encoding.UTF8,
            "application/merge-patch+json");

        var response = await PatchObject(new Uri(url, UriKind.Relative), content);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<BoardType>(responseContent, SerializerSettings.Default);

        if (result != null)
        {
            return result;
        }

        throw new Exception($"The returned object is not of type {nameof(BoardType)}");
    }

    #endregion Update

    #region Constructors

    /// <inheritdoc />
    public MaterialManagerClientMaterialBoards(HttpClient client) : base(client) { }

    /// <inheritdoc />
    public MaterialManagerClientMaterialBoards(Guid subscriptionOrPartnerId, string authorizationKey) : base(subscriptionOrPartnerId, authorizationKey) { }

    /// <inheritdoc />
    public MaterialManagerClientMaterialBoards(Guid subscriptionOrPartnerId, string authorizationKey, Uri baseUri) : base(subscriptionOrPartnerId, authorizationKey, baseUri) { }

    #endregion

    #region Create

    /// <inheritdoc />
    public async Task<BoardType> CreateBoardType(MaterialManagerRequestBoardType boardTypeRequest)
    {
        if (boardTypeRequest == null)
        {
            throw new ArgumentNullException(nameof(boardTypeRequest));
        }

        ValidateRequiredProperties(boardTypeRequest, recursive: true);

        var payload = JsonConvert.SerializeObject(boardTypeRequest, SerializerSettings.Default);
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await PostObject(new Uri(_BaseRoute, UriKind.Relative), content);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<BoardType>(responseContent, SerializerSettings.Default);

        if (result != null)
        {
            return result;
        }

        throw new Exception($"The returned object is not of type {nameof(BoardType)}");
    }

    /// <inheritdoc />
    public async Task<BoardType> CreateBoardType(MaterialManagerRequestBoardType boardTypeRequest, FileReference[] fileReferences)
    {
        if (boardTypeRequest == null)
        {
            throw new ArgumentNullException(nameof(boardTypeRequest));
        }

        if (fileReferences == null)
        {
            throw new ArgumentNullException(nameof(fileReferences));
        }

        ValidateRequiredProperties(boardTypeRequest, recursive: true);

        var missingFile = fileReferences.FirstOrDefault(f => !f.FileInfo.Exists);

        if (missingFile != null)
        {
            throw new FileNotFoundException($"File '{missingFile.FileInfo.FullName}' was not found.");
        }

        var missingReference = fileReferences.FirstOrDefault(f => string.IsNullOrWhiteSpace(f.Reference));

        if (missingReference != null)
        {
            throw new ArgumentException($"Reference for file '{missingReference.FileInfo.FullName}' is missing.");
        }

        var request = new HttpRequestMessage { Method = HttpMethod.Post };
        request.RequestUri = new Uri(_BaseRoute, UriKind.Relative);

        using var httpContent = new MultipartFormDataContent();

        var json = JsonConvert.SerializeObject(boardTypeRequest, SerializerSettings.Default);

        httpContent.Add(new StringContent(json), nameof(boardTypeRequest));

        foreach (var fileReference in fileReferences)
        {
            var fileStream = fileReference.FileInfo.OpenRead();

            HttpContent streamContent = new StreamContent(fileStream);
            httpContent.Add(streamContent, fileReference.Reference, fileReference.FileInfo.Name);
        }

        request.Content = httpContent;

        var response = await SendRequestAsync(request);

        await response.EnsureSuccessStatusCodeWithDetailsAsync(request);

        var result = await response.Content.ReadAsStringAsync();
        var responseObject = JsonConvert.DeserializeObject<BoardType>(result, SerializerSettings.Default);

        if (responseObject != null)
        {
            return responseObject;
        }

        throw new Exception($"The returned object is not of type {nameof(BoardType)}");
    }

    /// <inheritdoc />
    public async Task<BoardTypeAllocation> CreateBoardTypeAllocation(BoardTypeAllocationRequest boardTypeAllocationRequest)
    {
        if (boardTypeAllocationRequest == null)
        {
            throw new ArgumentNullException(nameof(boardTypeAllocationRequest));
        }

        ValidateRequiredProperties(boardTypeAllocationRequest);

        var payload = JsonConvert.SerializeObject(boardTypeAllocationRequest, SerializerSettings.Default);
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await PostObject(new Uri(_BoardTypeAllocationsRoute, UriKind.Relative), content);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<BoardTypeAllocation>(responseContent, SerializerSettings.Default);

        if (result != null)
        {
            return result;
        }

        throw new Exception($"The returned object is not of type {nameof(BoardTypeAllocation)}");
    }

    #endregion

    #region Read

    /// <inheritdoc />
    public async Task<IEnumerable<BoardType>?> GetBoardTypes()
    {
        return await RequestEnumerable<BoardType>(new Uri(_BaseRoute, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardType>?> GetBoardTypes(int take, int skip = 0)
    {
        var url = $"{_BaseRoute}?take={take}&skip={skip}";

        return await RequestEnumerable<BoardType>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardType>?> GetBoardTypes(DateTimeOffset changedSince)
    {
        var url = $"{_BaseRoute}?{nameof(changedSince)}={Uri.EscapeDataString(changedSince.ToString("o", CultureInfo.InvariantCulture))}";
        return await RequestEnumerable<BoardType>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardType>?> GetBoardTypes(DateTimeOffset changedSince, int take, int skip = 0)
    {
        var url = $"{_BaseRoute}?{nameof(changedSince)}={Uri.EscapeDataString(changedSince.ToString("o", CultureInfo.InvariantCulture))}&take={take}&skip={skip}";
        return await RequestEnumerable<BoardType>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<string>> GetDeletedBoardTypeCodes()
    {
        var url = $"{_BaseRoute}/deleted";
        return await RequestEnumerable<string>(new Uri(url, UriKind.Relative)) ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesIncludingDetails()
    {
        var url = $"{_BaseRoute}?{_IncludingDetails}=true";

        return await RequestEnumerable<BoardTypeDetails>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesIncludingDetails(int take, int skip = 0)
    {
        var url = $"{_BaseRoute}?take={take}&skip={skip}&{_IncludingDetails}=true";

        return await RequestEnumerable<BoardTypeDetails>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesIncludingDetails(DateTimeOffset changedSince)
    {
        var url = $"{_BaseRoute}?{nameof(changedSince)}={Uri.EscapeDataString(changedSince.ToString("o", CultureInfo.InvariantCulture))}&{_IncludingDetails}=true";
        return await RequestEnumerable<BoardTypeDetails>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesIncludingDetails(DateTimeOffset changedSince, int take, int skip = 0)
    {
        var url = $"{_BaseRoute}?{nameof(changedSince)}={Uri.EscapeDataString(changedSince.ToString("o", CultureInfo.InvariantCulture))}&take={take}&skip={skip}&{_IncludingDetails}=true";
        return await RequestEnumerable<BoardTypeDetails>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<BoardType?> GetBoardTypeByBoardCode(string boardCode)
    {
        return await GetBoardTypesByBoardCodes([boardCode]).FirstOrDefaultAsync();
    }

    /// <inheritdoc />
    public async Task<BoardTypeDetails?> GetBoardTypeByBoardCodeIncludingDetails(string boardCode)
    {
        return await GetBoardTypesByBoardCodesIncludingDetails([boardCode]).FirstOrDefaultAsync();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardType?>> GetBoardTypesByBoardCodes(IEnumerable<string> boardCodes)
    {
        if (boardCodes == null)
        {
            throw new ArgumentNullException(nameof(boardCodes));
        }

        var codes = boardCodes
            .Where(b => !string.IsNullOrWhiteSpace(b))
            .Distinct()
            .OrderBy(b => b).ToList();

        if (!codes.Any())
        {
            throw new ArgumentNullException(nameof(boardCodes), "At least one board code must be passed.");
        }

        var urls = CreateUrls(codes, _BoardCode);
        var boardTypes = new List<BoardType?>();

        foreach (var url in urls)
        {
            boardTypes.AddRange(await RequestEnumerable<BoardType>(new Uri(url, UriKind.Relative)) ?? Array.Empty<BoardType>());
        }

        return boardTypes;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeDetails?>> GetBoardTypesByBoardCodesIncludingDetails(IEnumerable<string> boardCodes)
    {
        if (boardCodes == null)
        {
            throw new ArgumentNullException(nameof(boardCodes));
        }

        var codes = boardCodes
            .Where(b => !string.IsNullOrWhiteSpace(b))
            .Distinct()
            .OrderBy(b => b).ToList();

        if (!codes.Any())
        {
            throw new ArgumentNullException(nameof(boardCodes), "At least one board code must be passed.");
        }

        var urls = CreateUrls(codes, _BoardCode, includingDetails: true);
        var boardTypesDetails = new List<BoardTypeDetails?>();

        foreach (var url in urls)
        {
            boardTypesDetails.AddRange(await RequestEnumerable<BoardTypeDetails>(new Uri(url, UriKind.Relative)) ?? Array.Empty<BoardTypeDetails>());
        }

        return boardTypesDetails;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardType>?> GetBoardTypesByMaterialCode(string materialCode)
    {
        var url = $"{_BaseRoute}?{_MaterialCode}={Uri.EscapeDataString(materialCode)}";

        return await RequestEnumerable<BoardType>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesByMaterialCodeIncludingDetails(string materialCode)
    {
        var url = $"{_BaseRoute}?{_MaterialCode}={Uri.EscapeDataString(materialCode)}&{_IncludingDetails}=true";

        return await RequestEnumerable<BoardTypeDetails>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardType>> GetBoardTypesByMaterialCodes(IEnumerable<string> materialCodes)
    {
        if (materialCodes == null)
        {
            throw new ArgumentNullException(nameof(materialCodes));
        }

        var codes = materialCodes
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct()
            .OrderBy(m => m)
            .ToList();

        if (!codes.Any())
        {
            throw new ArgumentNullException(nameof(materialCodes), "At least one material code must be passed.");
        }

        var urls = CreateUrls(codes, _MaterialCode);
        var boardTypes = new List<BoardType>();

        foreach (var url in urls)
        {
            boardTypes.AddRange(await RequestEnumerable<BoardType>(new Uri(url, UriKind.Relative)) ?? Array.Empty<BoardType>());
        }

        return boardTypes;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeDetails>> GetBoardTypesByMaterialCodesIncludingDetails(IEnumerable<string> materialCodes)
    {
        if (materialCodes == null)
        {
            throw new ArgumentNullException(nameof(materialCodes));
        }

        var codes = materialCodes
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct()
            .OrderBy(m => m)
            .ToList();

        if (!codes.Any())
        {
            throw new ArgumentNullException(nameof(materialCodes), "At least one material code must be passed.");
        }

        var urls = CreateUrls(codes, _MaterialCode, includingDetails: true);
        var boardTypesDetails = new List<BoardTypeDetails>();

        foreach (var url in urls)
        {
            boardTypesDetails.AddRange(await RequestEnumerable<BoardTypeDetails>(new Uri(url, UriKind.Relative)) ?? Array.Empty<BoardTypeDetails>());
        }

        return boardTypesDetails;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesByExternalSystemId(string externalSystemId, int take, int skip = 0, bool includingDetails = false)
    {
        if (string.IsNullOrWhiteSpace(externalSystemId))
        {
            throw new ArgumentException("External system id must not be null or empty.", nameof(externalSystemId));
        }

        // Preferred REST style: filter through the base collection route
        // GET /materialManager/materials/boards?externalSystemId=...
        var url = $"{_BaseRoute}?{_ExternalSystemId}={Uri.EscapeDataString(externalSystemId)}&take={take}&skip={skip}";

        if (includingDetails)
        {
            url += $"&{_IncludingDetails}=true";
        }

        return await RequestEnumerable<BoardTypeDetails>(new Uri(url, UriKind.Relative)) ?? [];
    }

    private static List<string> CreateUrls(IEnumerable<string> codes, string searchCode, string route = "",
        bool includingDetails = false, string baseRoute = _BaseRoute)
    {
        var urls = codes
            .Select(code => $"&{searchCode}={Uri.EscapeDataString(code)}")
            .Join(QueryParametersMaxLength)
            .Select(x => x.Remove(0, 1).Insert(0, "?"))
            .Select(parameter => includingDetails ? $"{baseRoute}{route}" + parameter + $"&{_IncludingDetails}=true" : $"{baseRoute}{route}" + parameter).ToList();
        return urls;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Material>?> GetMaterials(int take, int skip = 0)
    {
        var url = $"{_BaseRoute}/materials?take={take}&skip={skip}";
        return await RequestEnumerable<Material>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardMaterial>?> GetBoardMaterials(int take, int skip = 0)
    {
        var url = $"{_BaseRoute}/{_BoardMaterialsRoute}?take={take}&skip={skip}";
        return await RequestEnumerable<BoardMaterial>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardMaterialDetails>?> GetBoardMaterialsIncludingDetails(int take, int skip = 0)
    {
        var url = $"{_BaseRoute}/{_BoardMaterialsRoute}?take={take}&skip={skip}&{_IncludingDetails}=true";
        return await RequestEnumerable<BoardMaterialDetails>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardMaterial>?> GetBoardMaterialsByMaterialCodes(IEnumerable<string> materialCodes)
    {
        var urls = CreateBoardMaterialUrls(materialCodes, includingDetails: false);
        var materials = new List<BoardMaterial>();

        foreach (var url in urls)
        {
            materials.AddRange(await RequestEnumerable<BoardMaterial>(new Uri(url, UriKind.Relative)) ?? []);
        }

        return materials;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardMaterialDetails>?> GetBoardMaterialsByMaterialCodesIncludingDetails(IEnumerable<string> materialCodes)
    {
        var urls = CreateBoardMaterialUrls(materialCodes, includingDetails: true);
        var materials = new List<BoardMaterialDetails>();

        foreach (var url in urls)
        {
            materials.AddRange(await RequestEnumerable<BoardMaterialDetails>(new Uri(url, UriKind.Relative)) ?? []);
        }

        return materials;
    }

    private static List<string> CreateBoardMaterialUrls(IEnumerable<string> materialCodes, bool includingDetails)
    {
        if (materialCodes == null)
        {
            throw new ArgumentNullException(nameof(materialCodes));
        }

        var codes = materialCodes
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct()
            .OrderBy(m => m)
            .ToList();

        if (!codes.Any())
        {
            throw new ArgumentNullException(nameof(materialCodes), "At least one material code must be passed.");
        }

        return CreateUrls(codes, _MaterialCode, route: "/" + _BoardMaterialsRoute, includingDetails: includingDetails);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Material>?> GetMaterials(DateTimeOffset changedSince, int take, int skip = 0)
    {
        var url = $"{_BaseRoute}/materials?{nameof(changedSince)}={Uri.EscapeDataString(changedSince.ToString("o", CultureInfo.InvariantCulture))}&take={take}&skip={skip}";
        return await RequestEnumerable<Material>(new Uri(url, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Material>?> GetMaterialsByMaterialCodes(IEnumerable<string> materialCodes)
    {
        if (materialCodes == null)
        {
            throw new ArgumentNullException(nameof(materialCodes));
        }

        var codes = materialCodes
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct()
            .OrderBy(m => m)
            .ToList();

        if (!codes.Any())
        {
            throw new ArgumentNullException(nameof(materialCodes), "At least one material code must be passed.");
        }

        var urls = CreateUrls(codes, _MaterialCode, route: "/materials");
        var materials = new List<Material>();

        foreach (var url in urls)
        {
            materials.AddRange(await RequestEnumerable<Material>(new Uri(url, UriKind.Relative)) ?? []);
        }

        return materials;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeAllocation>?> GetBoardTypeAllocations()
    {
        return await RequestEnumerable<BoardTypeAllocation>(new Uri(_BoardTypeAllocationsRoute, UriKind.Relative)) ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeAllocation>?> GetBoardTypeAllocations(int take, int skip = 0)
    {
        var url = $"{_BoardTypeAllocationsRoute}?take={take}&skip={skip}";
        var result = await RequestEnumerable<BoardTypeAllocation>(new Uri(url, UriKind.Relative));
        return result ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeAllocation>?> GetBoardTypeAllocations(DateTimeOffset changedSince)
    {
        var url = $"{_BoardTypeAllocationsRoute}?{nameof(changedSince)}={Uri.EscapeDataString(changedSince.ToString("o", CultureInfo.InvariantCulture))}";
        return await RequestEnumerable<BoardTypeAllocation>(new Uri(url, UriKind.Relative)) ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeAllocation>?> GetBoardTypeAllocations(DateTimeOffset changedSince, int take, int skip = 0)
    {
        var url = $"{_BoardTypeAllocationsRoute}?{nameof(changedSince)}={Uri.EscapeDataString(changedSince.ToString("o", CultureInfo.InvariantCulture))}&take={take}&skip={skip}";
        return await RequestEnumerable<BoardTypeAllocation>(new Uri(url, UriKind.Relative)) ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeAllocation>?> GetBoardTypeAllocationsByAllocationNames(IEnumerable<string> allocationNames, int take, int skip = 0)
    {
        if (allocationNames == null)
        {
            throw new ArgumentNullException(nameof(allocationNames));
        }

        var names = allocationNames
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct()
            .OrderBy(n => n)
            .ToList();

        if (!names.Any())
        {
            throw new ArgumentException("At least one allocation name must be passed.", nameof(allocationNames));
        }

        // Preferred REST style: filter through the base collection route
        // GET /allocations?allocationName=...&allocationName=...
        var parameterChunks = names
            .Select(name => $"&{_AllocationNameParameter}={Uri.EscapeDataString(name)}")
            .Join(QueryParametersMaxLength)
            .Where(chunk => chunk.Length > 0)
            .ToList();

        if (parameterChunks.Count == 1)
        {
            var url = $"{_BoardTypeAllocationsRoute}?take={take}&skip={skip}{parameterChunks[0]}";
            return await RequestEnumerable<BoardTypeAllocation>(new Uri(url, UriKind.Relative)) ?? [];
        }

        // Many names need several requests, so take and skip are applied to the combined result instead of to each request.
        var allocations = new List<BoardTypeAllocation>();

        foreach (var parameters in parameterChunks)
        {
            var url = $"{_BoardTypeAllocationsRoute}?{parameters.Substring(1)}";
            allocations.AddRange(await RequestEnumerable<BoardTypeAllocation>(new Uri(url, UriKind.Relative)) ?? []);
        }

        return allocations.Skip(skip).Take(take).ToList();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeAllocation>?> SearchBoardTypeAllocations(string search, int take, int skip = 0)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            throw new ArgumentException("Search term must not be null or empty.", nameof(search));
        }

        // Preferred REST style: filter through the base collection route
        // GET /allocations?search=...
        var url = $"{_BoardTypeAllocationsRoute}?{_SearchParameter}={Uri.EscapeDataString(search)}&take={take}&skip={skip}";

        return await RequestEnumerable<BoardTypeAllocation>(new Uri(url, UriKind.Relative)) ?? [];
    }

    #endregion

    #region Delete

    /// <inheritdoc />
    public async Task DeleteBoardType(string boardCode)
    {
        var url = $"{_BaseRoute}?{_BoardCode}={Uri.EscapeDataString(boardCode)}";

        await DeleteObject(new Uri(url, UriKind.Relative)).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task DeleteBoardTypes(IEnumerable<string> boardCodes)
    {
        if (boardCodes == null)
        {
            throw new ArgumentNullException(nameof(boardCodes));
        }

        var codes = boardCodes
            .Where(b => !string.IsNullOrWhiteSpace(b))
            .Distinct()
            .OrderBy(b => b).ToList();

        if (!codes.Any())
        {
            throw new ArgumentNullException(nameof(boardCodes), "At least one board code must be passed.");
        }

        var urls = CreateUrls(codes, _BoardCode);

        foreach (var url in urls)
        {
            await DeleteObject(new Uri(url, UriKind.Relative)).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    public async Task DeleteBoardTypesByCodes(IEnumerable<string> boardCodes)
    {
        if (boardCodes == null)
        {
            throw new ArgumentNullException(nameof(boardCodes));
        }

        var codes = boardCodes
            .Where(b => !string.IsNullOrWhiteSpace(b))
            .Distinct()
            .OrderBy(b => b).ToList();

        if (!codes.Any())
        {
            throw new ArgumentNullException(nameof(boardCodes), "At least one board code must be passed.");
        }

        var urls = CreateUrls(codes, _BoardCode, baseRoute: _GatewayDeleteRoute);

        foreach (var url in urls)
        {
            await DeleteObject(new Uri(url, UriKind.Relative)).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    public async Task DeleteBoardTypeAllocations(IEnumerable<string> allocationNames)
    {
        if (allocationNames == null)
        {
            throw new ArgumentNullException(nameof(allocationNames));
        }

        var names = allocationNames
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct()
            .OrderBy(n => n)
            .ToList();

        if (!names.Any())
        {
            throw new ArgumentException("At least one allocation name must be passed.", nameof(allocationNames));
        }

        var query = new StringBuilder();
        foreach (var name in names)
        {
            query.Append(query.Length == 0 ? "?" : "&");
            query.Append($"allocationName={Uri.EscapeDataString(name)}");
        }

        var url = $"{_BoardTypeAllocationsRoute}{query}";

        await DeleteObject(new Uri(url, UriKind.Relative)).ConfigureAwait(false);
    }

    #endregion Delete

    #region statistics

    /// <inheritdoc />
    public Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(IEnumerable<string> materialCodes, BoardTypeType boardTypeType, DateTime from, DateTime to,
        TimeInterval interval = TimeInterval.Day)
    {
        if (materialCodes == null)
        {
            throw new ArgumentNullException(nameof(materialCodes));
        }

        var validMaterialCodes = materialCodes
            .Select(m => m.Trim())
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct()
            .OrderBy(m => m).ToList();

        if (!validMaterialCodes.Any())
        {
            throw new ArgumentNullException(nameof(materialCodes), "At least one material code must be passed.");
        }

        return GetBoardTypeInventoryHistoryInternalAsync(validMaterialCodes, boardTypeType, from, to, interval);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(DateTime from, DateTime to, TimeInterval interval = TimeInterval.Day)
    {
        return await GetBoardTypeInventoryHistoryInternalAsync(null, null, from, to, interval);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(IEnumerable<string> materialCodes, DateTime from, DateTime to, TimeInterval interval = TimeInterval.Day)
    {
        return await GetBoardTypeInventoryHistoryInternalAsync(materialCodes, null, from, to, interval);
    }

    /// <inheritdoc />
    public Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(IEnumerable<string> materialCodes, BoardTypeType boardTypeType, int daysBack,
        TimeInterval interval = TimeInterval.Day)
    {
        return GetBoardTypeInventoryHistoryAsync(materialCodes, boardTypeType, DateTime.Now.AddDays(-daysBack), DateTime.Now, interval);
    }

    /// <inheritdoc />
    public Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(int daysBack, TimeInterval interval = TimeInterval.Day)
    {
        return GetBoardTypeInventoryHistoryAsync(DateTime.Now.AddDays(-daysBack), DateTime.Now, interval);
    }

    /// <inheritdoc />
    public Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(IEnumerable<string> materialCodes, int daysBack, TimeInterval interval = TimeInterval.Day)
    {
        return GetBoardTypeInventoryHistoryAsync(materialCodes, DateTime.Now.AddDays(-daysBack), DateTime.Now, interval);
    }

    private async Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryInternalAsync(IEnumerable<string>? materialCodes, BoardTypeType? boardTypeType, DateTime from, DateTime to,
        TimeInterval interval = TimeInterval.Day)
    {
        IEnumerable<String> paths;
        if (materialCodes != null)
        {
            paths = materialCodes
                .Select(materialCode => $"&materialCode={Uri.EscapeDataString(materialCode)}")
                .Join(QueryParametersMaxLength)
                .Select(c =>
                    $"/{_BaseStatisticsRoute}/inventory/boards?interval={interval}&from={Uri.EscapeDataString(from.ToString("o", CultureInfo.InvariantCulture))}&to={Uri.EscapeDataString(to.ToString("o", CultureInfo.InvariantCulture))}" +
                    c);
        }
        else
        {
            paths =
            [
                $"/{_BaseStatisticsRoute}/inventory/boards?interval={interval}&from={Uri.EscapeDataString(from.ToString("o", CultureInfo.InvariantCulture))}&to={Uri.EscapeDataString(to.ToString("o", CultureInfo.InvariantCulture))}"
            ];
        }

        if (boardTypeType != null)
        {
            paths = paths.Select(c => c + $"&boardTypeType={boardTypeType}");
        }

        return await RequestEnumerableAsync<BoardTypeInventoryHistory>(paths.Select(c => new Uri(c, UriKind.Relative)));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<PartHistory>?> GetPartHistoryAsync(int daysBack, int take, int skip = 0)
    {
        var uri = $"/{_BaseStatisticsRoute}/usage/boards/parthistory?daysBack={daysBack}&take={take}&skip={skip}";

        return await RequestEnumerable<PartHistory>(new Uri(uri, UriKind.Relative));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<PartHistory>?> GetPartHistoryAsync(DateTime from, DateTime to, int take, int skip = 0)
    {
        var uri =
            $"/{_BaseStatisticsRoute}/usage/boards/parthistory?from={Uri.EscapeDataString(from.ToString("o", CultureInfo.InvariantCulture))}&to={Uri.EscapeDataString(to.ToString("o", CultureInfo.InvariantCulture))}&take={take}&skip={skip}";

        return await RequestEnumerable<PartHistory>(new Uri(uri, UriKind.Relative));
    }

    #endregion
}