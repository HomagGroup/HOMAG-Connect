using HomagConnect.ProductionManager.Contracts.ProductionItems;

using JsonSubTypes;

using Newtonsoft.Json;

namespace HomagConnect.ProductionAssist.Contracts.Worklist
{
    /// <summary>
    /// Entry of the worklist of a productionAssist workstation. Contains the complete production item, a reference to
    /// its order, and the workstation-specific values shown in the productionAssist workstation table.
    /// The <see cref="Type" /> property determines the concrete entry type when deserializing.
    /// </summary>
    /// <example>
    /// { "type": "Feedback", "item": { "type": "Part", "id": "P-0001", "barcode": "4711000001", "quantity": 2 },
    /// "orderNumber": "10001234", "orderName": "Kitchen Miller", "orderNumberExternal": "ERP-4711", "customerName": "Muster GmbH",
    /// "lastFeedbackWorkstationId": "6f9619ff-8b86-d011-b42d-00cf4fc964ff", "remainingQuantity": 1, "producedQuantity": 1, "quantityOfReworks": 0 }
    /// </example>
    [JsonConverter(typeof(JsonSubtypes), nameof(Type))]
    [JsonSubtypes.KnownSubType(typeof(FeedbackWorklistEntry), WorklistEntryType.Feedback)]
    [JsonSubtypes.KnownSubType(typeof(SortingWorklistEntry), WorklistEntryType.Sorting)]
    [JsonSubtypes.KnownSubType(typeof(ReworkWorklistEntry), WorklistEntryType.Rework)]
    [JsonSubtypes.KnownSubType(typeof(CuttingWorklistEntry), WorklistEntryType.Cutting)]
    [JsonSubtypes.KnownSubType(typeof(CuttingWorklistEntry), WorklistEntryType.Nesting)]
    public class WorklistEntry
    {
        /// <summary>
        /// Kind of workstation the entry belongs to, which determines the concrete contract the entry is deserialized to.
        /// </summary>
        /// <example>Feedback</example>
        [JsonProperty(Order = 0)]
        public virtual WorklistEntryType Type { get; set; }

        /// <summary>
        /// Complete production item (for example a part or an assembly group) the entry refers to.
        /// </summary>
        /// <example>{ "type": "Part", "id": "P-0001", "barcode": "4711000001", "quantity": 2 }</example>
        [JsonProperty(Order = 1)]
        public ProductionItemBase Item { get; set; } = null!;

        /// <summary>
        /// Number of the order the item belongs to.
        /// </summary>
        /// <example>10001234</example>
        [JsonProperty(Order = 2)]
        public string? OrderNumber { get; set; }

        /// <summary>
        /// Complete name of the order the item belongs to.
        /// </summary>
        /// <example>Kitchen Miller</example>
        [JsonProperty(Order = 3)]
        public string? OrderName { get; set; }

        /// <summary>
        /// Order number in the external system (for example the ERP), if available.
        /// </summary>
        /// <example>ERP-4711</example>
        [JsonProperty(Order = 4)]
        public string? OrderNumberExternal { get; set; }

        /// <summary>
        /// Name of the customer of the order, if available.
        /// </summary>
        /// <example>Muster GmbH</example>
        [JsonProperty(Order = 5)]
        public string? CustomerName { get; set; }

        /// <summary>
        /// Identifier of the last workstation where feedback was given for the item, or <c>null</c> if no feedback was given yet.
        /// Use <see cref="IProductionAssistClient.GetWorkstations" /> to resolve the workstation name. The value may also identify
        /// intelliDivide, which is not part of the workstation list.
        /// </summary>
        /// <example>6f9619ff-8b86-d011-b42d-00cf4fc964ff</example>
        [JsonProperty(Order = 6)]
        public Guid? LastFeedbackWorkstationId { get; set; }
    }
}
