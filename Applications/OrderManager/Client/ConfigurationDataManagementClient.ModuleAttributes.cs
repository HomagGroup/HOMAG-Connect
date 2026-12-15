using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

namespace HomagConnect.OrderManager.Client
{
    public partial class ConfigurationDataManagementClient
    {
        /// <inheritdoc />
        public async Task<IEnumerable<ModuleAttributeOverview>> GetModuleAttributes(string libraryId)
        {
            var uri = new Uri(ModuleAttributesRoute(libraryId), UriKind.Relative);
            return await RequestEnumerable<ModuleAttributeOverview>(uri) ?? [];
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

        private static string ModuleAttributesRoute(string libraryId)
        {
            return $"{_baseRoute}/{Uri.EscapeDataString(libraryId)}/moduleAttributes";
        }

        private static string ModuleAttributeSelectionsRoute(string libraryId, string attributeId)
        {
            return $"{ModuleAttributesRoute(libraryId)}/{Uri.EscapeDataString(attributeId)}/selections";
        }
    }
}
