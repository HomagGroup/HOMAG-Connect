using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

using HomagConnect.ProductionAssist.Contracts.Cutting.Enumerations;

using Newtonsoft.Json;

namespace HomagConnect.ProductionAssist.Contracts.Worklist
{
    /// <summary>
    /// Entry of the worklist of a cutting or nesting workstation: a part of a pattern of a job assigned to the workstation.
    /// Entries are available until the job is deleted.
    /// </summary>
    /// <example>
    /// { "type": "Cutting", "item": { "type": "Part", "id": "P-0001", "barcode": "4711000001", "quantity": 2 },
    /// "order": { "orderNumber": "10001234", "orderName": "Kitchen Miller" }, "jobId": "7d6d4f52-6a9c-4bd5-8e9b-0d7d58ec7d8c",
    /// "patternId": "0b9f6c1e-52a8-4a3e-9d52-8d3b0c1f7a10", "patternIndex": 0, "cuttingState": "Started", "partSequence": "1.3",
    /// "boardCode": "P2_Gold_Craft_Oak_19.0_2800_2070", "cuttingQuantity": 1, "cuttingQuantityTotal": 2, "stripName": "S1" }
    /// </example>
    public class CuttingWorklistEntry : WorklistEntry
    {
        /// <summary>
        /// <see cref="WorklistEntryType.Cutting" /> or <see cref="WorklistEntryType.Nesting" />, depending on the workstation type.
        /// </summary>
        /// <example>Cutting</example>
        [JsonProperty(Order = 0)]
        [DefaultValue(WorklistEntryType.Cutting)]
        public override WorklistEntryType Type { get; set; } = WorklistEntryType.Cutting;

        /// <summary>
        /// Unique identifier of the cutting or nesting job.
        /// </summary>
        /// <example>7d6d4f52-6a9c-4bd5-8e9b-0d7d58ec7d8c</example>
        [JsonProperty(Order = 20)]
        [Required]
        public Guid JobId { get; set; }

        /// <summary>
        /// Unique identifier of the pattern within the job.
        /// </summary>
        /// <example>0b9f6c1e-52a8-4a3e-9d52-8d3b0c1f7a10</example>
        [JsonProperty(Order = 21)]
        [Required]
        public Guid PatternId { get; set; }

        /// <summary>
        /// Index of the run (repetition) of the pattern the part belongs to, starting at 0.
        /// </summary>
        /// <example>0</example>
        [JsonProperty(Order = 22)]
        [Required]
        [Range(0, int.MaxValue)]
        public int PatternIndex { get; set; }

        /// <summary>
        /// Cutting state of the part: <see cref="CuttingState.NotStarted" />, <see cref="CuttingState.Started" /> or <see cref="CuttingState.Finished" />.
        /// </summary>
        /// <example>Started</example>
        [JsonProperty(Order = 23)]
        public CuttingState CuttingState { get; set; }

        /// <summary>
        /// Position of the part in the job, formatted as pattern number and part number separated by dots.
        /// </summary>
        /// <example>1.3</example>
        [JsonProperty(Order = 24)]
        public string? PartSequence { get; set; }

        /// <summary>
        /// Code of the board the part is cut from.
        /// </summary>
        /// <example>P2_Gold_Craft_Oak_19.0_2800_2070</example>
        [JsonProperty(Order = 25)]
        public string? BoardCode { get; set; }

        /// <summary>
        /// Quantity of the part cut in this pattern run.
        /// </summary>
        /// <example>1</example>
        [JsonProperty(Order = 26)]
        [Range(0, int.MaxValue)]
        public int CuttingQuantity { get; set; }

        /// <summary>
        /// Total quantity of the part in the job.
        /// </summary>
        /// <example>2</example>
        [JsonProperty(Order = 27)]
        [Range(0, int.MaxValue)]
        public int CuttingQuantityTotal { get; set; }

        /// <summary>
        /// Name of the strip the part is cut from. Only provided for cutting workstations.
        /// </summary>
        /// <example>S1</example>
        [JsonProperty(Order = 28)]
        public string? StripName { get; set; }
    }
}
