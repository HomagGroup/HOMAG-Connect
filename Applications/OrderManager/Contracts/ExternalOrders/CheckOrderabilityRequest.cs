using Newtonsoft.Json;

namespace HomagConnect.OrderManager.Contracts.ExternalOrders;

/// <summary>
/// Request to check if orders of an external system, for example a webshop embedding the salesPortal, can be ordered.
/// </summary>
/// <example>
/// { "orderIds": [ "6d1f8a3c-2b7e-4f0a-9c5d-8e4b1a7f3c20" ] }
/// </example>
public class CheckOrderabilityRequest
{
    /// <summary>
    /// Ids of the orders to check. Max. 1000 ids, duplicates are checked once.
    /// </summary>
    /// <example>[ "6d1f8a3c-2b7e-4f0a-9c5d-8e4b1a7f3c20" ]</example>
    [JsonProperty(Order = 1)]
    public List<string>? OrderIds { get; set; }
}
