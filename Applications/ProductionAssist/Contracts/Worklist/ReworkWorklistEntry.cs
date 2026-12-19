using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

using HomagConnect.Base.Contracts.Enumerations;
using HomagConnect.ProductionManager.Contracts.Rework;

using Newtonsoft.Json;

namespace HomagConnect.ProductionAssist.Contracts.Worklist
{
    /// <summary>
    /// Entry of the worklist of a rework workstation. Contains all reworks including completed ones, except reworks of archived orders.
    /// </summary>
    /// <example>
    /// { "type": "Rework", "item": { "type": "Part", "id": "P-0001", "barcode": "4711000001", "quantity": 2 },
    /// "order": { "orderNumber": "10001234", "orderName": "Kitchen Miller" }, "reworkId": "RW-2025-0001", "quantityOfReworks": 1,
    /// "state": "Pending", "capturedAt": "2025-03-14T08:42:15+00:00", "category": "Edgebanding", "reason": "PartDamaged",
    /// "lastWorkstationGroup": "Edgebanding" }
    /// </example>
    public class ReworkWorklistEntry : WorklistEntry
    {
        /// <inheritdoc />
        [JsonProperty(Order = 0)]
        [DefaultValue(WorklistEntryType.Rework)]
        public override WorklistEntryType Type { get; set; } = WorklistEntryType.Rework;

        /// <summary>
        /// Unique identifier of the rework.
        /// </summary>
        /// <example>RW-2025-0001</example>
        [JsonProperty(Order = 20)]
        public string? ReworkId { get; set; }

        /// <summary>
        /// Number of items to rework.
        /// </summary>
        /// <example>1</example>
        [JsonProperty(Order = 21)]
        [Range(0, int.MaxValue)]
        public int QuantityOfReworks { get; set; }

        /// <summary>
        /// Processing state of the rework.
        /// </summary>
        /// <example>Pending</example>
        [JsonProperty(Order = 22)]
        public ReworkState State { get; set; }

        /// <summary>
        /// Date and time the rework was captured.
        /// </summary>
        /// <example>2025-03-14T08:42:15+00:00</example>
        [JsonProperty(Order = 23)]
        public DateTimeOffset? CapturedAt { get; set; }

        /// <summary>
        /// Production step the rework is assigned to.
        /// </summary>
        /// <example>Edgebanding</example>
        [JsonProperty(Order = 24)]
        public ReworkCategory Category { get; set; }

        /// <summary>
        /// Reason why the item has to be reworked.
        /// </summary>
        /// <example>PartDamaged</example>
        [JsonProperty(Order = 25)]
        public ReworkReason Reason { get; set; }

        /// <summary>
        /// Workstation group in which the item was processed last before the rework was captured.
        /// </summary>
        /// <example>Edgebanding</example>
        [JsonProperty(Order = 26)]
        public WorkstationGroup? LastWorkstationGroup { get; set; }
    }
}
