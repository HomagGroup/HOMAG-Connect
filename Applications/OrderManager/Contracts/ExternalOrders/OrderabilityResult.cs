using Newtonsoft.Json;

namespace HomagConnect.OrderManager.Contracts.ExternalOrders;

/// <summary>
/// Orderability of a single order of an external system.
/// </summary>
public class OrderabilityResult
{
    /// <summary>
    /// Order id as sent in the request.
    /// </summary>
    /// <example>6d1f8a3c-2b7e-4f0a-9c5d-8e4b1a7f3c20</example>
    [JsonProperty(Order = 1)]
    public string OrderId { get; set; } = string.Empty;

    /// <summary>
    /// Orderability of the order.
    /// </summary>
    /// <example>Ok</example>
    [JsonProperty(Order = 2)]
    public OrderabilityStatus Status { get; set; }
}
