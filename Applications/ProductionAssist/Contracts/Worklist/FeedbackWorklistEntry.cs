using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

using Newtonsoft.Json;

namespace HomagConnect.ProductionAssist.Contracts.Worklist
{
    /// <summary>
    /// Open entry of the worklist of a feedback workstation, which means an item with a remaining quantity.
    /// </summary>
    /// <example>
    /// { "type": "Feedback", "item": { "type": "Part", "id": "P-0001", "barcode": "4711000001", "quantity": 2 },
    /// "order": { "orderNumber": "10001234", "orderName": "Kitchen Miller" }, "lastFeedbackWorkstationId": "6f9619ff-8b86-d011-b42d-00cf4fc964ff",
    /// "remainingQuantity": 1, "producedQuantity": 1, "quantityOfReworks": 0, "allChildrenCompleted": false,
    /// "preconditions": { "requiresDividing": true, "statusDividing": "Completed" } }
    /// </example>
    public class FeedbackWorklistEntry : WorklistEntry
    {
        /// <inheritdoc />
        [JsonProperty(Order = 0)]
        [DefaultValue(WorklistEntryType.Feedback)]
        public override WorklistEntryType Type { get; set; } = WorklistEntryType.Feedback;

        /// <summary>
        /// Quantity of the item that still has to be reported as produced.
        /// </summary>
        /// <example>1</example>
        [JsonProperty(Order = 20)]
        [Range(0, int.MaxValue)]
        public int RemainingQuantity { get; set; }

        /// <summary>
        /// Quantity of the item that has already been reported as produced.
        /// </summary>
        /// <example>1</example>
        [JsonProperty(Order = 21)]
        [Range(0, int.MaxValue)]
        public int ProducedQuantity { get; set; }

        /// <summary>
        /// Number of reworks captured for the item.
        /// </summary>
        /// <example>0</example>
        [JsonProperty(Order = 22)]
        [Range(0, int.MaxValue)]
        public int QuantityOfReworks { get; set; }

        /// <summary>
        /// <c>true</c> if all sub-items of the item (for example the parts of an assembly group) are completed.
        /// </summary>
        /// <example>false</example>
        [JsonProperty(Order = 23)]
        public bool AllChildrenCompleted { get; set; }

        /// <summary>
        /// Production steps the item requires and the production state of the item in each step.
        /// </summary>
        [JsonProperty(Order = 24)]
        public ProductionPreconditions? Preconditions { get; set; }
    }
}
