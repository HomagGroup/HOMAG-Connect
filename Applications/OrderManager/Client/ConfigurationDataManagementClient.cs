using HomagConnect.Base.Client;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.CustomTables;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

namespace HomagConnect.OrderManager.Client
{
    /// <inheritdoc cref="IConfigurationDataManagementClient" />
    public class ConfigurationDataManagementClient : ClientBase, IConfigurationDataManagementClient
    {
        private const string _BaseRoute = "api/orderManager/configurationDataManagement/libraries";

        /// <inheritdoc />
        public ConfigurationDataManagementClient(HttpClient client) : base(client) { }

        /// <inheritdoc />
        public ConfigurationDataManagementClient(Guid subscriptionOrPartnerId, string authorizationKey) : base(subscriptionOrPartnerId, authorizationKey) { }

        /// <inheritdoc />
        public ConfigurationDataManagementClient(Guid subscriptionOrPartnerId, string authorizationKey, Uri baseUri) : base(subscriptionOrPartnerId, authorizationKey, baseUri) { }

        /// <inheritdoc />
        public async Task<IEnumerable<LibraryOverview>> GetLibraries()
        {
            var uri = new Uri(_BaseRoute, UriKind.Relative);
            return await RequestEnumerable<LibraryOverview>(uri) ?? Array.Empty<LibraryOverview>();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<CustomTableOverview>> GetCustomTables(string libraryId)
        {
            var uri = new Uri($"{CustomTablesRoute(libraryId)}", UriKind.Relative);
            return await RequestEnumerable<CustomTableOverview>(uri) ?? Array.Empty<CustomTableOverview>();
        }

        /// <inheritdoc />
        public async Task<CustomTableStructure?> GetCustomTableStructure(string libraryId, string customTableId)
        {
            var uri = new Uri($"{CustomTableRoute(libraryId, customTableId)}/structure", UriKind.Relative);
            return await RequestObject<CustomTableStructure>(uri);
        }

        /// <inheritdoc />
        public async Task<CustomTableData?> GetCustomTableData(string libraryId, string customTableId)
        {
            var uri = new Uri($"{CustomTableRoute(libraryId, customTableId)}/data", UriKind.Relative);
            return await RequestObject<CustomTableData>(uri);
        }

        /// <inheritdoc />
        public async Task<SetCustomTableDataResult> SetCustomTableData(string libraryId, string customTableId, SetCustomTableDataRequest request)
        {
            var uri = new Uri($"{CustomTableRoute(libraryId, customTableId)}/data", UriKind.Relative);

            return await PutObject<SetCustomTableDataRequest, SetCustomTableDataResult>(uri, request);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<ModuleAttributeOverview>> GetModuleAttributes(string libraryId)
        {
            var uri = new Uri(ModuleAttributesRoute(libraryId), UriKind.Relative);
            return await RequestEnumerable<ModuleAttributeOverview>(uri) ?? Array.Empty<ModuleAttributeOverview>();
        }

        /// <inheritdoc />
        public async Task<ModuleAttributeSelectionStructure?> GetModuleAttributeSelectionStructure(string libraryId, string attributeId)
        {
            var uri = new Uri($"{ModuleAttributeSelectionsRoute(libraryId, attributeId)}/structure", UriKind.Relative);
            return await RequestObject<ModuleAttributeSelectionStructure>(uri);
        }

        /// <inheritdoc />
        public async Task<ModuleAttributeSelectionData?> GetModuleAttributeSelectionData(string libraryId, string attributeId)
        {
            var uri = new Uri($"{ModuleAttributeSelectionsRoute(libraryId, attributeId)}/data", UriKind.Relative);
            return await RequestObject<ModuleAttributeSelectionData>(uri);
        }

        /// <inheritdoc />
        public async Task<SetModuleAttributeSelectionDataResult> SetModuleAttributeSelectionData(string libraryId, string attributeId, SetModuleAttributeSelectionDataRequest request)
        {
            var uri = new Uri($"{ModuleAttributeSelectionsRoute(libraryId, attributeId)}/data", UriKind.Relative);
            return await PutObject<SetModuleAttributeSelectionDataRequest, SetModuleAttributeSelectionDataResult>(uri, request);
        }

        /// <inheritdoc />
        public async Task<CustomTableSyncStateData> StartCustomTableSync(string libraryId, string customTableId)
        {
            var uri = new Uri($"{CustomTableRoute(libraryId, customTableId)}/sync", UriKind.Relative);
            return await PostWithoutBody<CustomTableSyncStateData>(uri);
        }

        /// <inheritdoc />
        public async Task<CustomTableSyncStateData?> GetCustomTableSyncState(string libraryId, string customTableId, string correlationId)
        {
            var uri = new Uri($"{CustomTableRoute(libraryId, customTableId)}/sync/{Uri.EscapeDataString(correlationId)}", UriKind.Relative);

            return await RequestObject<CustomTableSyncStateData>(uri, true);
        }

        private static string CustomTablesRoute(string libraryId)
        {
            return $"{_BaseRoute}/{Uri.EscapeDataString(libraryId)}/customTables";
        }

        private static string CustomTableRoute(string libraryId, string customTableId)
        {
            return $"{CustomTablesRoute(libraryId)}/{Uri.EscapeDataString(customTableId)}";
        }

        private static string ModuleAttributesRoute(string libraryId)
        {
            return $"{_BaseRoute}/{Uri.EscapeDataString(libraryId)}/moduleAttributes";
        }

        private static string ModuleAttributeSelectionsRoute(string libraryId, string attributeId)
        {
            return $"{ModuleAttributesRoute(libraryId)}/{Uri.EscapeDataString(attributeId)}/selections";
        }
    }
}
