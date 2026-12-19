using HomagConnect.Base.Client;
using HomagConnect.Base.Extensions;
using HomagConnect.Base.Services;
using HomagConnect.ProductionAssist.Contracts;
using HomagConnect.ProductionAssist.Contracts.Worklist;
using HomagConnect.ProductionManager.Contracts.ProductionItems;

namespace HomagConnect.ProductionAssist.Client
{
    /// <summary>
    /// ProductionAssistClient
    /// </summary>
    public class ProductionAssistClient : ServiceBase, IProductionAssistClient
    {
        /// <summary>
        /// ProductionAssistCuttingClient
        /// </summary>
        public ProductionAssistCuttingClient Cutting { get; set; }

        /// <summary>
        /// ProductionAssistFeedbackClient 
        /// </summary>
        public ProductionAssistFeedbackClient Feedback { get; set; }

        /// <summary>
        /// ProductionAssistNestingClient
        /// </summary>
        public ProductionAssistNestingClient Nesting { get; set; }

        /// <inheritdoc />
        protected override IEnumerable<ClientBase?> ChildClients => [Cutting, Nesting, Feedback];

        #region Constructors

        /// <inheritdoc />
        public ProductionAssistClient(HttpClient client) : base(client)
        {
            Cutting = new ProductionAssistCuttingClient(client);
            Nesting = new ProductionAssistNestingClient(client);
            Feedback = new ProductionAssistFeedbackClient(client);
        }

        /// <inheritdoc />
        public ProductionAssistClient(Guid subscriptionOrPartnerId, string authorizationKey) : base(subscriptionOrPartnerId, authorizationKey)
        {
            Cutting = new ProductionAssistCuttingClient(subscriptionOrPartnerId, authorizationKey);
            Nesting = new ProductionAssistNestingClient(subscriptionOrPartnerId, authorizationKey);
            Feedback = new ProductionAssistFeedbackClient(subscriptionOrPartnerId, authorizationKey);
        }

        /// <inheritdoc />
        public ProductionAssistClient(Guid subscriptionOrPartnerId, string authorizationKey, Uri? baseUri) : base(subscriptionOrPartnerId, authorizationKey, baseUri)
        {
            Cutting = new ProductionAssistCuttingClient(subscriptionOrPartnerId, authorizationKey, baseUri);
            Nesting = new ProductionAssistNestingClient(subscriptionOrPartnerId, authorizationKey, baseUri);
            Feedback = new ProductionAssistFeedbackClient(subscriptionOrPartnerId, authorizationKey, baseUri);
        }

        #endregion Constructors

        /// <inheritdoc />
        public async Task<ProductionItemBase?> GetOrderItem(string identifier)
        {
            var orderItems = await GetOrderItems([identifier]);

            return orderItems?.FirstOrDefault();
        }

        /// <inheritdoc />
        public async Task<ProductionItemBase[]?> GetOrderItems(string[] identifiers)
        {
            const string parameter = "identifier";
            const string endpoint = "api/productionAssist/orderItems";

        var uris = identifiers.Select(i => i.Trim())
                .Where( i =>!string.IsNullOrWhiteSpace(i))
                .Select(code => $"&{parameter}={Uri.EscapeDataString(code)}")
                .Join(QueryParametersMaxLength)
                .Select(x => x.TrimStart('&'))
                .Select(p => $"{endpoint}?{p}")
                .Select(c => new Uri(c, UriKind.Relative));

            return (await RequestEnumerableAsync<ProductionItemBase>(uris)).ToArray();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<Workstation>?> GetWorkstations()
        {
            const string uri = "api/productionAssist/workstations";

            return (await RequestEnumerable<Workstation>(new Uri(uri, UriKind.Relative)));
        }

        /// <inheritdoc />
        public async Task<IEnumerable<WorklistEntry>?> GetWorklist(Guid workstationId, SortingMode? sortingMode = null, int take = 1000, int skip = 0)
        {
            if (take <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(take), take, "Take must be greater than 0.");
            }

            if (skip < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(skip), skip, "Skip must not be negative.");
            }

            var uri = $"api/productionAssist/workstations/{workstationId}/worklist?take={take}&skip={skip}";

            if (sortingMode.HasValue)
            {
                uri += $"&sortingMode={sortingMode.Value}";
            }

            return await RequestEnumerable<WorklistEntry>(new Uri(uri, UriKind.Relative));
        }
    }
}