using HomagConnect.Base.Contracts.Converter;

using Newtonsoft.Json;

namespace HomagConnect.ProductionAssist.Contracts.Worklist
{
    /// <summary>
    /// Production state of an item in a production step (for example dividing or edgebanding). Serialized as the member name.
    /// </summary>
    [JsonConverter(typeof(TolerantEnumConverter))]
    public enum ProductionStepState
    {
        /// <summary>
        /// The state is not available, for example because no feedback workstation is configured for the production step.
        /// Also used when a newer API version returns an additional value.
        /// </summary>
        NotAvailable,

        /// <summary>
        /// The item does not need the production step.
        /// </summary>
        NotRequired,

        /// <summary>
        /// The production step has not been started for the item.
        /// </summary>
        NotStarted,

        /// <summary>
        /// The item is in production in the production step.
        /// </summary>
        InProduction,

        /// <summary>
        /// The production step has been completed for the item.
        /// </summary>
        Completed
    }
}
