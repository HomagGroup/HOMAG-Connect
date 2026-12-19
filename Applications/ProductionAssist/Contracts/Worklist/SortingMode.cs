using HomagConnect.Base.Contracts.Converter;

using Newtonsoft.Json;

namespace HomagConnect.ProductionAssist.Contracts.Worklist
{
    /// <summary>
    /// List of a sorting workstation an entry belongs to. Serialized as the member name.
    /// </summary>
    [JsonConverter(typeof(TolerantEnumConverter))]
    public enum SortingMode
    {
        /// <summary>
        /// The item has to be stored in the sorting storage.
        /// </summary>
        Store,

        /// <summary>
        /// The item is in the sorting storage and has to be removed.
        /// </summary>
        Remove
    }
}
