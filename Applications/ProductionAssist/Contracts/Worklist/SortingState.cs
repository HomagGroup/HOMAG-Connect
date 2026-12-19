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
        /// The sorting state is not known, for example because a newer API version returns an additional value.
        /// </summary>
        Unknown,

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
