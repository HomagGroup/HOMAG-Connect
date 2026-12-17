using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.CustomTables;

namespace HomagConnect.OrderManager.Client
{
    public partial class ConfigurationDataManagementClient
    {
        /// <inheritdoc />
        public async Task<IEnumerable<CustomTableOverview>> GetCustomTables(string libraryId)
        {
            var uri = new Uri($"{CustomTablesRoute(libraryId)}", UriKind.Relative);
            return await RequestEnumerable<CustomTableOverview>(uri) ?? [];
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
            return $"{_baseRoute}/{Uri.EscapeDataString(libraryId)}/customTables";
        }

        private static string CustomTableRoute(string libraryId, string customTableId)
        {
            return $"{CustomTablesRoute(libraryId)}/{Uri.EscapeDataString(customTableId)}";
        }
    }
}
