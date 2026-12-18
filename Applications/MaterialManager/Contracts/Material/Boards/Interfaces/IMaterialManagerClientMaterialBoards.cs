using HomagConnect.Base.Contracts;
using HomagConnect.Base.Contracts.Enumerations;
using HomagConnect.MaterialManager.Contracts.Common;
using HomagConnect.MaterialManager.Contracts.Request;
using HomagConnect.MaterialManager.Contracts.Statistics;
using HomagConnect.MaterialManager.Contracts.Update;

namespace HomagConnect.MaterialManager.Contracts.Material.Boards.Interfaces
{
    /// <summary>
    /// materialMaterial Client for boards
    /// </summary>
    public interface IMaterialManagerClientMaterialBoards
    {
        /// <summary>
        /// Creates the board type in materialManager.
        /// </summary>
        /// <returns>The created board type <see cref="BoardType" />.</returns>
        Task<BoardType> CreateBoardType(MaterialManagerRequestBoardType boardTypeRequest);

        /// <summary>
        /// Creates the board type in materialManager.
        /// </summary>
        /// <returns>The created board type <see cref="BoardType" />.</returns>
        Task<BoardType> CreateBoardType(MaterialManagerRequestBoardType boardTypeRequest, FileReference[] fileReferences);

        /// <summary>
        /// Creates the board type allocation in materialManager.
        /// </summary>
        /// <returns>The created board type allocation <see cref="BoardTypeAllocation" />.</returns>
        Task<BoardTypeAllocation> CreateBoardTypeAllocation(BoardTypeAllocationRequest boardTypeAllocationRequest);

        /// <summary>
        /// Delete board type by board code.
        /// </summary>
        /// <param name="boardCode"></param>
        /// <returns></returns>
        Task DeleteBoardType(string boardCode);

        /// <summary>
        /// Deletes board type allocations by allocation names.
        /// </summary>
        Task DeleteBoardTypeAllocations(IEnumerable<string> allocationNames);

        /// <summary>
        /// Delete board types by board codes.
        /// </summary>
        Task DeleteBoardTypes(IEnumerable<string> boardCode);

        /// <summary>
        /// Delete board types by board codes trough file agent controller.
        /// </summary>
        Task DeleteBoardTypesByCodes(IEnumerable<string> boardCode);

        /// <summary>
        /// Gets all board type allocations.
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 allocations. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetBoardTypeAllocations(int, int)" />.
        /// </remarks>
        Task<IEnumerable<BoardTypeAllocation>?> GetBoardTypeAllocations();

        /// <summary>
        /// Gets the board type allocations paginated.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<BoardTypeAllocation>?> GetBoardTypeAllocations(int take, int skip = 0);

        /// <summary>
        /// Gets all board type allocations changed since a specific date.
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 allocations. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetBoardTypeAllocations(DateTimeOffset, int, int)" />.
        /// </remarks>
        Task<IEnumerable<BoardTypeAllocation>?> GetBoardTypeAllocations(DateTimeOffset changedSince);

        /// <summary>
        /// Gets only the board type allocations changed since a specific date.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<BoardTypeAllocation>?> GetBoardTypeAllocations(DateTimeOffset changedSince, int take, int skip = 0);

        /// <summary>
        /// Gets the board type allocations paginated by allocation name.
        /// </summary>
        /// <remarks>
        /// <paramref name="take" /> can be at most 100,000. <paramref name="take" /> and <paramref name="skip" /> apply to the whole
        /// result, also when many names have to be sent in several requests.
        /// </remarks>
        Task<IEnumerable<BoardTypeAllocation>?> GetBoardTypeAllocationsByAllocationNames(IEnumerable<string> allocationNames, int take, int skip = 0);

        /// <summary>
        /// Gets the board type by board code.
        /// </summary>
        Task<BoardType?> GetBoardTypeByBoardCode(string boardCode);
        
        /// <summary>
        /// Gets the board type by board code including details (inventory, allocation, images).
        /// </summary>
        /// <param name="boardCode"></param>
        /// <returns></returns>
        Task<BoardTypeDetails?> GetBoardTypeByBoardCodeIncludingDetails(string boardCode);

        /// <summary>
        /// Gets all board types.
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 board types. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetBoardTypes(int, int)" />.
        /// </remarks>
        Task<IEnumerable<BoardType>?> GetBoardTypes();

        /// <summary>
        /// Gets the board types paginated.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<BoardType>?> GetBoardTypes(int take, int skip = 0);

        /// <summary>
        /// Gets all board types changed since a specific date.
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 board types. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetBoardTypes(DateTimeOffset, int, int)" />.
        /// </remarks>
        Task<IEnumerable<BoardType>?> GetBoardTypes(DateTimeOffset changedSince);

        /// <summary>
        /// Gets only the board types changed since a specific date.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<BoardType>?> GetBoardTypes(DateTimeOffset changedSince, int take, int skip = 0);

        /// <summary>
        /// Gets the board type codes that have been deleted since a last time when it was checked.
        /// </summary>
        Task<IEnumerable<string>> GetDeletedBoardTypeCodes();

        /// <summary>
        /// Gets the board types by board codes.
        /// </summary>
        /// <returns>The board types sorted by <see cref="BoardType.MaterialCode" /> and <see cref="BoardType.BoardCode" />.</returns>
        Task<IEnumerable<BoardType?>> GetBoardTypesByBoardCodes(IEnumerable<string> boardCodes);

        /// <summary>
        /// Gets the board types by board codes including details (inventory, allocation, images).
        /// </summary>
        /// <returns>The board types sorted by <see cref="BoardType.MaterialCode" /> and <see cref="BoardType.BoardCode" />.</returns>
        Task<IEnumerable<BoardTypeDetails?>> GetBoardTypesByBoardCodesIncludingDetails(IEnumerable<string> boardCodes);

        /// <summary>
        /// Gets the board types by material code.
        /// </summary>
        /// <returns>The board types sorted by <see cref="BoardType.BoardCode" />.</returns>
        Task<IEnumerable<BoardType>?> GetBoardTypesByMaterialCode(string materialCode);

        /// <summary>
        /// Gets the board types by material code including details (inventory, allocation, images).
        /// </summary>
        /// <returns>The board types sorted by <see cref="BoardType.BoardCode" />.</returns>
        Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesByMaterialCodeIncludingDetails(string materialCode);

        /// <summary>
        /// Gets the board types by material codes.
        /// </summary>
        /// <returns>The board types sorted by <see cref="BoardType.MaterialCode" /> and <see cref="BoardType.BoardCode" />.</returns>
        Task<IEnumerable<BoardType>> GetBoardTypesByMaterialCodes(IEnumerable<string> materialCodes);

        /// <summary>
        /// Gets the board types by material codes including details (inventory, allocation, images).
        /// </summary>
        /// <returns>The board types sorted by <see cref="BoardType.MaterialCode" /> and <see cref="BoardType.BoardCode" />.</returns>
        Task<IEnumerable<BoardTypeDetails>> GetBoardTypesByMaterialCodesIncludingDetails(IEnumerable<string> materialCodes);

        /// <summary>
        /// Gets all board types including details (inventory, allocation, images).
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 board types. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetBoardTypesIncludingDetails(int, int)" />.
        /// </remarks>
        Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesIncludingDetails();

        /// <summary>
        /// Gets the board types paginated including details (inventory, allocation, images).
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesIncludingDetails(int take, int skip = 0);

        /// <summary>
        /// Gets all board types changed since a specific date including details (inventory, allocation, images).
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 board types. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetBoardTypesIncludingDetails(DateTimeOffset, int, int)" />.
        /// </remarks>
        Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesIncludingDetails(DateTimeOffset changedSince);

        /// <summary>
        /// Gets only the board types changed since a specific date including details (inventory, allocation, images).
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesIncludingDetails(DateTimeOffset changedSince, int take, int skip = 0);

        /// <summary>
        /// Gets the board types by external system id.
        /// </summary>
        /// <param name="externalSystemId">The external system id linked to one or more board types.</param>
        /// <param name="take">The maximum number of board types to return.</param>
        /// <param name="skip">The number of board types to skip. Defaults to <c>0</c>.</param>
        /// <param name="includingDetails">
        /// Set to <c>true</c> to populate inventory, allocations, and additional data on the returned board types.
        /// Defaults to <c>false</c>.
        /// </param>
        /// <returns>The board types matching the external system id sorted by <see cref="BoardType.BoardCode" />.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="externalSystemId" /> is null or whitespace.</exception>
        Task<IEnumerable<BoardTypeDetails>?> GetBoardTypesByExternalSystemId(string externalSystemId, int take, int skip = 0, bool includingDetails = false);

        /// <summary>
        /// Gets a paginated list of materials.
        /// </summary>
        /// <param name="take">The number of materials to return.</param>
        /// <param name="skip">The number of materials to skip.</param>
        /// <returns>A collection of <see cref="Material" />.</returns>
        Task<IEnumerable<Material>?> GetMaterials(int take, int skip = 0);

        /// <summary>
        /// Gets a paginated list of board materials.
        /// </summary>
        /// <param name="take">Maximum number of board materials to return.</param>
        /// <param name="skip">Number of board materials to skip before returning results. Defaults to <c>0</c>.</param>
        /// <returns>A collection of <see cref="BoardMaterial" />.</returns>
        Task<IEnumerable<BoardMaterial>?> GetBoardMaterials(int take, int skip = 0);

        /// <summary>
        /// Gets a paginated list of board materials including details.
        /// </summary>
        /// <param name="take">Maximum number of board materials to return.</param>
        /// <param name="skip">Number of board materials to skip before returning results. Defaults to <c>0</c>.</param>
        /// <returns>A collection of <see cref="BoardMaterialDetails" />.</returns>
        Task<IEnumerable<BoardMaterialDetails>?> GetBoardMaterialsIncludingDetails(int take, int skip = 0);

        /// <summary>
        /// Gets board materials by material codes.
        /// </summary>
        /// <param name="materialCodes">One or more material codes. At least one non-empty value is required.</param>
        /// <returns>A collection of <see cref="BoardMaterial" />.</returns>
        Task<IEnumerable<BoardMaterial>?> GetBoardMaterialsByMaterialCodes(IEnumerable<string> materialCodes);

        /// <summary>
        /// Gets board materials by material codes including details.
        /// </summary>
        /// <param name="materialCodes">One or more material codes. At least one non-empty value is required.</param>
        /// <returns>A collection of <see cref="BoardMaterialDetails" />.</returns>
        Task<IEnumerable<BoardMaterialDetails>?> GetBoardMaterialsByMaterialCodesIncludingDetails(IEnumerable<string> materialCodes);
        
        /// <summary>
        /// Gets only the materials changed since a specific date.
        /// </summary>
        /// <param name="changedSince">The date to filter the materials.</param>
        /// <param name="take">The number of materials to return.</param>
        /// <param name="skip">The number of materials to skip.</param>
        /// <returns>A collection of <see cref="Material" />.</returns>
        Task<IEnumerable<Material>?> GetMaterials(DateTimeOffset changedSince, int take, int skip = 0);

        /// <summary>
        /// Gets the materials by material codes.
        /// </summary>
        /// <param name="materialCodes">A collection of material codes.</param>
        /// <returns>A collection of <see cref="Material" /> objects.</returns>
        Task<IEnumerable<Material>?> GetMaterialsByMaterialCodes(IEnumerable<string> materialCodes);

        /// <summary>
        /// Search the board type allocations.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<BoardTypeAllocation>?> SearchBoardTypeAllocations(string search, int take, int skip = 0);

        /// <summary>
        /// Update board type by board code.
        /// </summary>
        Task<BoardType> UpdateBoardType(string boardTypeCode, MaterialManagerUpdateBoardType boardTypeUpdate);

        /// <summary>
        /// Update board type by board code with file references.
        /// </summary>
        Task<BoardType> UpdateBoardType(string boardTypeCode, MaterialManagerUpdateBoardType boardTypeUpdate, FileReference[] fileReferences);

        /// <summary>
        /// Updates the board type allocation in materialManager.
        /// </summary>
        /// <returns>The updated board type allocation <see cref="BoardTypeAllocation" />.</returns>
        Task<IEnumerable<BoardTypeAllocation>?> UpdateBoardTypeAllocation(string allocationName, BoardTypeAllocationUpdate boardTypeAllocationUpdate);

        /// <summary>
        /// Partially updates the board type identified by the board code using merge-patch semantics.
        /// </summary>
        /// <param name="boardCode">The code of the board type to patch.</param>
        /// <param name="patchData">The properties to update.</param>
        /// <returns>The patched board type <see cref="BoardType" />.</returns>
        Task<BoardType> PatchBoardType(string boardCode, PatchBuilder<BoardType> patchData);

        #region Inventory History

        /// <summary>
        /// Get <see cref="BoardType" /> inventory history for specific material codes and <see cref="BoardTypeType" />.
        /// </summary>
        Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(IEnumerable<string> materialCodes, BoardTypeType boardTypeType, DateTime from, DateTime to, TimeInterval interval = TimeInterval.Day);

        /// <summary>
        /// Get <see cref="BoardType" /> inventory history for all board types.
        /// </summary>
        Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(DateTime from, DateTime to, TimeInterval interval = TimeInterval.Day);

        /// <summary>
        /// Get <see cref="BoardType" /> inventory history for specific material codes.
        /// </summary>
        Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(IEnumerable<string> materialCodes, DateTime from, DateTime to, TimeInterval interval = TimeInterval.Day);

        /// <summary>
        /// Get <see cref="BoardType" /> inventory history for specific material codes and <see cref="BoardTypeType" />.
        /// </summary>
        Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(IEnumerable<string> materialCodes, BoardTypeType boardTypeType, int daysBack, TimeInterval interval = TimeInterval.Day);

        /// <summary>
        /// Get <see cref="BoardType" /> inventory history for all board types.
        /// </summary>
        Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(int daysBack, TimeInterval interval = TimeInterval.Day);

        /// <summary>
        /// Get <see cref="BoardType" /> inventory history for specific material codes.
        /// </summary>
        Task<IEnumerable<BoardTypeInventoryHistory>> GetBoardTypeInventoryHistoryAsync(IEnumerable<string> materialCodes, int daysBack, TimeInterval interval = TimeInterval.Day);

        /// <summary>
        /// Get the PartHistory by interval dates
        /// </summary>
        Task<IEnumerable<PartHistory>?> GetPartHistoryAsync(DateTime from, DateTime to, int take, int skip = 0);

        /// <summary>
        /// Get the PartHistory by a fixed number of days back
        /// </summary>
        Task<IEnumerable<PartHistory>?> GetPartHistoryAsync(int daysBack, int take, int skip = 0);

        #endregion

        #region Storage Import
        
        /// <summary>
        /// /// Import storage inventory
        /// </summary>
        Task<ImportInventoryResponse> ImportInventory(ImportInventoryRequest data);

        /// <summary>
        /// Get import state by correlation id
        /// </summary>
        Task<ImportStateResponse> GetImportState(string correlationId);

        /// <summary>
        /// Updates the service availability check for the given service name.
        /// </summary>
        /// <param name="serviceName">The service name to check availability for.</param>
        /// <param name="details">Optional additional details as key-value pairs.</param>
        Task UpdateServiceAvailabilityCheck(string serviceName, Dictionary<string, string> details = null);

        #endregion

        #region Catalog

        /// <summary>
        /// Gets board types from the Tadamo catalog.
        /// </summary>
        /// <param name="take">The maximum number of catalog items to return.</param>
        /// <param name="skip">The number of items to skip before returning results.</param>
        /// <param name="manufacturers">Optional manufacturer names to filter by.</param>
        /// <param name="decorCode">Optional decor code to filter by (exact match).</param>
        /// <param name="embossingTop">Optional top embossing value to filter by (exact match).</param>
        /// <param name="embossingBottom">Optional bottom embossing value to filter by (exact match).</param>
        /// <returns>A collection of <see cref="BoardType" /> from the catalog.</returns>
        Task<IEnumerable<BoardType>?> GetBoardTypesFromCatalog(int take = 100000, int skip = 0, string[]? manufacturers = null,
            string? decorCode = null, string? embossingTop = null, string? embossingBottom = null);
#endregion
    }
}