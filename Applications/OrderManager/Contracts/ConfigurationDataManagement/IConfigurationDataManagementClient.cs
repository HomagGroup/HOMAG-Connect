
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.CustomTables;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

namespace HomagConnect.OrderManager.Contracts.ConfigurationDataManagement;

/// <summary>
/// Client for the configuration data management (cDM) functions of the OrderManager, giving read and write access to the
/// custom tables and module attribute selections of a library and starting custom table synchronization with materialManager.
/// </summary>
/// <remarks>
/// All methods throw a <see cref="HomagConnect.Base.Contracts.Exceptions.ProblemDetailsException" /> when the request is
/// rejected, for example because the library or custom table does not exist.
/// </remarks>
public interface IConfigurationDataManagementClient
{
    /// <summary>
    /// List of available configuration data management libraries.
    /// </summary>
    /// <returns>The available libraries; an empty list if there are none.</returns>
    Task<IEnumerable<LibraryOverview>> GetLibraries();

    /// <summary>
    /// List of custom tables of the specified library.
    /// </summary>
    /// <param name="libraryId">The name of the library, which is its unique identifier.</param>
    /// <returns>The custom tables of the library; an empty list if the library has none.</returns>
    Task<IEnumerable<CustomTableOverview>> GetCustomTables(string libraryId);

    /// <summary>
    /// Reads the structure (column definitions) of a custom table, including its ETag.
    /// </summary>
    /// <param name="libraryId">The name of the library, which is its unique identifier.</param>
    /// <param name="customTableId">The id of the custom table.</param>
    /// <returns>The column definitions and ETag of the custom table, or <c>null</c> if the response contains no data.</returns>
    Task<CustomTableStructure?> GetCustomTableStructure(string libraryId, string customTableId);

    /// <summary>
    /// Reads the complete content (all rows) of a custom table, including its ETag.
    /// </summary>
    /// <param name="libraryId">The name of the library, which is its unique identifier.</param>
    /// <param name="customTableId">The id of the custom table.</param>
    /// <returns>The rows and ETag of the custom table, or <c>null</c> if the response contains no data.</returns>
    Task<CustomTableData?> GetCustomTableData(string libraryId, string customTableId);

    /// <summary>
    /// Replaces the complete content of a custom table in a single call. All existing rows that are not part of the request
    /// are removed. When <see cref="SetCustomTableDataRequest.ETag" /> is set, the change is only applied if the current
    /// content still matches it; otherwise the call fails and nothing is changed, so a concurrent change is not overwritten.
    /// </summary>
    /// <param name="libraryId">The name of the library, which is its unique identifier.</param>
    /// <param name="customTableId">The id of the custom table.</param>
    /// <param name="request">The new content together with the optional ETag to check against.</param>
    /// <returns>The outcome of the update.</returns>
    Task<SetCustomTableDataResult> SetCustomTableData(string libraryId, string customTableId, SetCustomTableDataRequest request);

    /// <summary>
    /// Lists the module attributes of a library.
    /// </summary>
    /// <param name="libraryId">The name of the library, which is its unique identifier.</param>
    /// <returns>The module attributes; an empty list if the library has none.</returns>
    Task<IEnumerable<ModuleAttributeOverview>> GetModuleAttributes(string libraryId);

    /// <summary>
    /// Reads the column definitions of a module attribute's selections.
    /// </summary>
    /// <param name="libraryId">The name of the library, which is its unique identifier.</param>
    /// <param name="attributeId">The id of the module attribute.</param>
    /// <returns>The selection structure, or <c>null</c> if the response contains no data.</returns>
    Task<ModuleAttributeSelectionStructure?> GetModuleAttributeSelectionStructure(string libraryId, string attributeId);

    /// <summary>
    /// Reads all selections of a module attribute and their content ETag.
    /// </summary>
    /// <param name="libraryId">The name of the library, which is its unique identifier.</param>
    /// <param name="attributeId">The id of the module attribute.</param>
    /// <returns>The selection rows and their ETag, or <c>null</c> if the response contains no data.</returns>
    Task<ModuleAttributeSelectionData?> GetModuleAttributeSelectionData(string libraryId, string attributeId);

    /// <summary>
    /// Replaces all selections of a module attribute. Existing rows omitted from the request are removed.
    /// When a content ETag is supplied, the replacement is rejected if the selections have changed since that version.
    /// </summary>
    /// <param name="libraryId">The name of the library, which is its unique identifier.</param>
    /// <param name="attributeId">The id of the module attribute.</param>
    /// <param name="request">The complete replacement rows and an optional content ETag.</param>
    /// <returns>The outcome of the replacement, including any validation feedback.</returns>
    Task<SetModuleAttributeSelectionDataResult> SetModuleAttributeSelectionData(string libraryId, string attributeId, SetModuleAttributeSelectionDataRequest request);

    /// <summary>
    /// Starts the synchronization of a custom table linked to materialManager. The synchronization runs asynchronously; use
    /// <see cref="CustomTableSyncStateData.CorrelationId" /> with <see cref="GetCustomTableSyncState" /> to follow its progress.
    /// If the synchronization cannot be started, <see cref="CustomTableSyncStateData.CorrelationId" /> is an empty string.
    /// </summary>
    /// <param name="libraryId">The name of the library, which is its unique identifier.</param>
    /// <param name="customTableId">The id of the custom table to synchronize.</param>
    /// <returns>
    /// The result of the start request. If the synchronization cannot be started, for example because the custom table is not
    /// linked, <see cref="CustomTableSyncStateData.State" /> is <see cref="CustomTableSyncState.Error" /> and
    /// <see cref="CustomTableSyncStateData.ErrorTexts" /> contains the reason; no exception is thrown in this case.
    /// </returns>
    Task<CustomTableSyncStateData> StartCustomTableSync(string libraryId, string customTableId);

    /// <summary>
    /// Current state and progress of a custom table synchronization.
    /// </summary>
    /// <param name="libraryId">The name of the library, which is its unique identifier.</param>
    /// <param name="customTableId">The id of the synchronized custom table.</param>
    /// <param name="correlationId">The correlation id returned by <see cref="StartCustomTableSync" />.</param>
    /// <returns>
    /// The state, progress, errors and warnings of the synchronization,
    /// or <c>null</c> if no synchronization exists for the given correlation id.
    /// </returns>
    /// <exception cref="HomagConnect.Base.Contracts.Exceptions.ProblemDetailsException">The service returned an error other than 404 (Not Found).</exception>
    Task<CustomTableSyncStateData?> GetCustomTableSyncState(string libraryId, string customTableId, string correlationId);
}
