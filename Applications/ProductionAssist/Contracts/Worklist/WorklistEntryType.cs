using HomagConnect.Base.Contracts.Converter;

using Newtonsoft.Json;

namespace HomagConnect.ProductionAssist.Contracts.Worklist
{
    /// <summary>
    /// Kind of workstation a <see cref="WorklistEntry" /> belongs to. Determines which workstation-specific properties
    /// the entry contains. Serialized as the member name.
    /// </summary>
    [JsonConverter(typeof(TolerantEnumConverter))]
    public enum WorklistEntryType
    {
        /// <summary>
        /// The entry type is not known to this client version. Only the common properties are available.
        /// </summary>
        Unknown,

        /// <summary>
        /// Entry of a feedback workstation, see <see cref="FeedbackWorklistEntry" />.
        /// </summary>
        Feedback,

        /// <summary>
        /// Entry of a sorting workstation, see <see cref="SortingWorklistEntry" />.
        /// </summary>
        Sorting,

        /// <summary>
        /// Entry of a rework workstation, see <see cref="ReworkWorklistEntry" />.
        /// </summary>
        Rework,

        /// <summary>
        /// Entry of a cutting workstation, see <see cref="CuttingWorklistEntry" />.
        /// </summary>
        Cutting,

        /// <summary>
        /// Entry of a nesting workstation, see <see cref="CuttingWorklistEntry" />.
        /// </summary>
        Nesting
    }
}
