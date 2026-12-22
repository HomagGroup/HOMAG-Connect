namespace HomagConnect.OrderManager.Contracts.ExternalOrders;

/// <summary>
/// Orderability of an order of an external system.
/// </summary>
public enum OrderabilityStatus
{
    /// <summary>
    /// The order is a draft and its price calculation is finished, it can be ordered.
    /// </summary>
    Ok = 0,

    /// <summary>
    /// The order is a draft, but its price calculation is not finished.
    /// </summary>
    Changed = 1,

    /// <summary>
    /// The order does not exist, is not bound to an external system or is no longer a draft.
    /// </summary>
    NotFound = 2
}
