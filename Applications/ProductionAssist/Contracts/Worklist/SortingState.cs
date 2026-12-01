using HomagConnect.Base.Contracts.Converter;

using Newtonsoft.Json;

namespace HomagConnect.ProductionAssist.Contracts.Worklist
{
    /// <summary>
    /// Sorting state of an item in the sorting storage. Serialized as the member name.
    /// </summary>
    [JsonConverter(typeof(TolerantEnumConverter))]
    public enum SortingState
    {
        /// <summary>
        /// Sorting of the item has not started yet.
        /// </summary>
        NotStarted,

        /// <summary>
        /// Part of the item quantity has been stored.
        /// </summary>
        Started,

        /// <summary>
        /// The complete item quantity has been stored.
        /// </summary>
        Placed,

        /// <summary>
        /// The item has been removed from the sorting storage and archived.
        /// </summary>
        Archived
    }
}
