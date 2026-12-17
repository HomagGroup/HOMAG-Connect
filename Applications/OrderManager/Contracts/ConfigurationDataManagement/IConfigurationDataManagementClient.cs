namespace HomagConnect.OrderManager.Contracts.ConfigurationDataManagement;

/// <summary>
/// Client for the configuration data management (cDM) functions of the OrderManager, giving read and write access to the
/// custom tables and module attribute selections of a library and starting custom table synchronization with materialManager.
/// </summary>
/// <remarks>
/// All methods throw a <see cref="HomagConnect.Base.Contracts.Exceptions.ProblemDetailsException" /> when the request is
/// rejected, for example because the library or custom table does not exist.
/// </remarks>
public partial interface IConfigurationDataManagementClient
{
    /// <summary>
    /// List of available configuration data management libraries.
    /// </summary>
    /// <returns>The available libraries; an empty list if there are none.</returns>
    Task<IEnumerable<LibraryOverview>> GetLibraries();
}
