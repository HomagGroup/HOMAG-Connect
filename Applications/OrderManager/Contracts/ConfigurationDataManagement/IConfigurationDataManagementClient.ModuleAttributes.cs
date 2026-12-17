using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

namespace HomagConnect.OrderManager.Contracts.ConfigurationDataManagement;

public partial interface IConfigurationDataManagementClient
{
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
}
