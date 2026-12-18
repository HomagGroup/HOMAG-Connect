using HomagConnect.Base.Contracts;
using HomagConnect.MaterialManager.Contracts.Common;
using HomagConnect.MaterialManager.Contracts.Delete;
using HomagConnect.MaterialManager.Contracts.Request;
using HomagConnect.MaterialManager.Contracts.Statistics;
using HomagConnect.MaterialManager.Contracts.Update;

namespace HomagConnect.MaterialManager.Contracts.Material.Edgebands.Interfaces
{
    /// <summary>
    /// Interface for MaterialManager Edgebands Client.
    /// </summary>
    public interface IMaterialManagerClientMaterialEdgebands
    {
        /// <summary>
        /// Creates the edgeband type in materialManager.
        /// </summary>
        /// <returns>The created edgeband type <see cref="EdgebandType" />.</returns>
        Task<EdgebandType> CreateEdgebandType(MaterialManagerRequestEdgebandType edgebandTypeRequest);

        /// <summary>
        /// Creates the edgeband type in materialManager.
        /// </summary>
        /// <returns>The created edgeband type <see cref="EdgebandType" />.</returns>
        Task<EdgebandType> CreateEdgebandType(MaterialManagerRequestEdgebandType edgebandTypeRequest, FileReference[] fileReferences);

        /// <summary>
        /// Creates the edgeband type allocation in materialManager.
        /// </summary>
        /// <param name="edgebandTypeAllocationRequest"></param>
        /// <returns></returns>
        Task<EdgebandTypeAllocation> CreateEdgebandTypeAllocation(EdgebandTypeAllocationRequest edgebandTypeAllocationRequest);

        /// <summary>
        /// Deletes the edgeband by its edgeband code.
        /// </summary>
        Task DeleteEdgebandType(string edgebandCode);

        /// <summary>
        /// Deletes the edgeband type allocation in materialManager.
        /// </summary>
        /// <param name="edgebandTypeAllocationDelete"></param>
        /// <returns></returns>
        Task DeleteEdgebandTypeAllocation(EdgebandTypeAllocationDelete edgebandTypeAllocationDelete);

        /// <summary>
        /// Delete edgebands by edgeband codes.
        /// </summary>
        Task DeleteEdgebandTypes(IEnumerable<string> edgebandCodes);

        /// <summary>
        /// Gets the edgeband type allocation from materialManager.
        /// </summary>
        /// <param name="order"></param>
        /// <param name="customer"></param>
        /// <param name="project"></param>
        /// <param name="edgebandCode"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException">Thrown when no allocation matches the given values.</exception>
        Task<EdgebandTypeAllocation> GetEdgebandTypeAllocation(string order, string customer, string project, string edgebandCode);

        /// <summary>
        /// Gets all edgeband type allocations from materialManager.
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<EdgebandTypeAllocation>> GetEdgebandTypeAllocations();

        /// <summary>
        /// Gets all edgeband type allocations changed since the given date from materialManager.
        /// </summary>
        /// <param name="changedSince"></param>
        /// <returns></returns>
        Task<IEnumerable<EdgebandTypeAllocation>> GetEdgebandTypeAllocations(DateTimeOffset changedSince);

        /// <summary>
        /// Gets an edgeband by edgeband code.
        /// </summary>
        /// <param name="edgebandCode"></param>
        /// <returns></returns>
        Task<EdgebandType?> GetEdgebandTypeByEdgebandCode(string edgebandCode);

        /// <summary>
        /// Gets an edgeband by edgeband code including details.
        /// </summary>
        /// <param name="edgebandCode"></param>
        /// <returns></returns>
        Task<EdgebandTypeDetails?> GetEdgebandTypeByEdgebandCodeIncludingDetails(string edgebandCode);

        /// <summary>
        /// Get <see cref="EdgeInventoryHistory" /> inventory history for edgebands<see cref="EdgebandType" />.
        /// </summary>
        Task<IEnumerable<EdgeInventoryHistory>> GetEdgebandTypeInventoryHistoryAsync(DateTime from, DateTime to);

        /// <summary>
        /// Get <see cref="EdgeInventoryHistory" /> inventory history for edgebands<see cref="EdgebandType" />.
        /// </summary>
        Task<IEnumerable<EdgeInventoryHistory>> GetEdgebandTypeInventoryHistoryAsync(int daysBack);

        /// <summary>
        /// Gets all edgebands.
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 edgeband types. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetEdgebandTypes(int, int)" />.
        /// </remarks>
        Task<IEnumerable<EdgebandType>?> GetEdgebandTypes();

        /// <summary>
        /// Gets the edgebands paginated.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<EdgebandType>?> GetEdgebandTypes(int take, int skip = 0);

        /// <summary>
        /// Gets all edgeband types changed since the given date.
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 edgeband types. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetEdgebandTypes(DateTimeOffset, int, int)" />.
        /// </remarks>
        Task<IEnumerable<EdgebandType>?> GetEdgebandTypes(DateTimeOffset changedSince);

        /// <summary>
        /// Gets only the edgeband types changed since the given date.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<EdgebandType>?> GetEdgebandTypes(DateTimeOffset changedSince, int take, int skip = 0);

        /// <summary>
        /// Gets edgebands by edgeband codes.
        /// </summary>
        /// <param name="edgebandCodes"></param>
        /// <returns>The edgeband types sorted by <see cref="EdgebandType.EdgebandCode" />.</returns>
        Task<IEnumerable<EdgebandType?>> GetEdgebandTypesByEdgebandCodes(IEnumerable<string> edgebandCodes);

        /// <summary>
        /// Gets edgebands by edgeband codes including details.
        /// </summary>
        /// <param name="edgebandCodes"></param>
        /// <returns>The edgeband types sorted by <see cref="EdgebandType.EdgebandCode" />.</returns>
        Task<IEnumerable<EdgebandTypeDetails?>> GetEdgebandTypesByEdgebandCodesIncludingDetails(IEnumerable<string> edgebandCodes);

        #region Catalog

        /// <summary>
        /// Gets edgeband types from the Tadamo catalog.
        /// </summary>
        /// <param name="take">The maximum number of catalog items to return.</param>
        /// <param name="skip">The number of items to skip before returning results.</param>
        /// <param name="manufacturers">Optional manufacturer names to filter by.</param>
        /// <param name="decorCode">Optional decor code to filter by (exact match).</param>
        /// <param name="embossingTop">Optional top embossing value to filter by (exact match).</param>
        /// <param name="embossingBottom">Optional bottom embossing value to filter by (exact match).</param>
        /// <returns>A collection of <see cref="EdgebandType" /> from the catalog.</returns>
        Task<IEnumerable<EdgebandType>?> GetEdgebandTypesFromCatalog(int take = 100000, int skip = 0, string[]? manufacturers = null,
            string? decorCode = null, string? embossingTop = null, string? embossingBottom = null);

        #endregion

        /// <summary>
        /// Gets all edgebands including details.
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 edgeband types. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetEdgebandTypesIncludingDetails(int, int)" />.
        /// </remarks>
        Task<IEnumerable<EdgebandTypeDetails>?> GetEdgebandTypesIncludingDetails();

        /// <summary>
        /// Gets the edgebands paginated including details.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<EdgebandTypeDetails>?> GetEdgebandTypesIncludingDetails(int take, int skip = 0);

        /// <summary>
        /// Gets all edgeband types changed since the given date including details.
        /// </summary>
        /// <remarks>
        /// Returns up to 100,000 edgeband types. If more exist, the request fails with a message that explains how to page with
        /// <see cref="GetEdgebandTypesIncludingDetails(DateTimeOffset, int, int)" />.
        /// </remarks>
        Task<IEnumerable<EdgebandTypeDetails>?> GetEdgebandTypesIncludingDetails(DateTimeOffset changedSince);

        /// <summary>
        /// Gets only the edgeband types changed since the given date including details.
        /// </summary>
        /// <remarks><paramref name="take" /> can be at most 100,000.</remarks>
        Task<IEnumerable<EdgebandTypeDetails>?> GetEdgebandTypesIncludingDetails(DateTimeOffset changedSince, int take, int skip = 0);

        /// <summary>
        /// Get all <see cref="TapioMachine" /> licensed for material api. />.
        /// </summary>
        Task<IEnumerable<TapioMachine>?> GetLicensedMachines();

        /// <summary>
        /// Get all technology macros for a machine.
        /// </summary>
        /// <param name="tapioMachineId">The machine id from tapio.</param>
        Task<IEnumerable<string>?> GetTechnologyMacrosFromMachine(string tapioMachineId);

        /// <summary>
        /// Updates the requested edgeband type by its edgebandCode in materialManager.
        /// </summary>
        Task<EdgebandType> UpdateEdgebandType(string edgebandCode, MaterialManagerUpdateEdgebandType edgebandTypeUpdate);

        /// <summary>
        /// Updates the requested edgeband type by its edgebandCode in materialManager with image.
        /// </summary>
        Task<EdgebandType> UpdateEdgebandType(string edgebandCode, MaterialManagerUpdateEdgebandType edgebandTypeUpdate, FileReference[] fileReferences);

        /// <summary>
        /// Updates the requested edgeband type allocation in materialManager.
        /// </summary>
        /// <param name="edgebandTypeAllocationUpdate"></param>
        /// <returns></returns>
        Task<EdgebandTypeAllocation> UpdateEdgebandTypeAllocation(EdgebandTypeAllocationUpdate edgebandTypeAllocationUpdate);

        /// <summary>
        /// Gets edgeband types by external system id.
        /// </summary>
        /// <param name="externalSystemId">The external system id linked to one or more edgeband types.</param>
        /// <param name="take">The maximum number of edgeband types to return.</param>
        /// <param name="skip">The number of edgeband types to skip. Defaults to <c>0</c>.</param>
        /// <param name="includingDetails">
        /// Set to <c>true</c> to populate inventory and additional data on the returned edgeband types.
        /// Defaults to <c>false</c>.
        /// </param>
        /// <returns>The edgeband types matching the external system id sorted by <see cref="EdgebandType.EdgebandCode" />.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="externalSystemId" /> is null or whitespace.</exception>
        Task<IEnumerable<EdgebandTypeDetails>?> GetEdgebandTypesByExternalSystemId(string externalSystemId, int take, int skip = 0, bool includingDetails = false);

        /// <summary>
        /// Partially updates the edgeband type identified by the edgeband code using merge-patch semantics.
        /// </summary>
        /// <param name="edgebandCode">The code of the edgeband type to patch.</param>
        /// <param name="patchData">The properties to update.</param>
        /// <returns>The patched edgeband type <see cref="EdgebandType" />.</returns>
        Task<EdgebandType> PatchEdgebandType(string edgebandCode, PatchBuilder<EdgebandType> patchData);
    }
}