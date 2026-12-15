using HomagConnect.Base.Client;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement;

namespace HomagConnect.OrderManager.Client
{
    /// <inheritdoc cref="IConfigurationDataManagementClient" />
    public partial class ConfigurationDataManagementClient : ClientBase, IConfigurationDataManagementClient
    {
        private const string _baseRoute = "api/orderManager/configurationDataManagement/libraries";

        /// <inheritdoc />
        public ConfigurationDataManagementClient(HttpClient client) : base(client) { }

        /// <inheritdoc />
        public ConfigurationDataManagementClient(Guid subscriptionOrPartnerId, string authorizationKey) : base(subscriptionOrPartnerId, authorizationKey) { }

        /// <inheritdoc />
        public ConfigurationDataManagementClient(Guid subscriptionOrPartnerId, string authorizationKey, Uri baseUri) : base(subscriptionOrPartnerId, authorizationKey, baseUri) { }

        /// <inheritdoc />
        public async Task<IEnumerable<LibraryOverview>> GetLibraries()
        {
            var uri = new Uri(_baseRoute, UriKind.Relative);
            return await RequestEnumerable<LibraryOverview>(uri) ?? [];
        }
    }
}
