using Newtonsoft.Json;

namespace HomagConnect.OrderManager.Contracts.ExternalOrders;

/// <summary>
/// Orderability of the requested orders of an external system.
/// </summary>
/// <example>
/// { "results": [ { "orderId": "6d1f8a3c-2b7e-4f0a-9c5d-8e4b1a7f3c20", "status": "Ok" } ] }
/// </example>
public class CheckOrderabilityResponse
{
    /// <summary>
    /// One result per distinct requested order id, in request order.
    /// Empty if no order ids or more than 1000 order ids were requested.
    /// </summary>
    [JsonProperty(Order = 1)]
    public List<OrderabilityResult> Results { get; set; } = [];
}
