using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

using HomagConnect.Base.Contracts;

using Newtonsoft.Json;

namespace HomagConnect.ProductionAssist.Contracts.Worklist
{
    /// <summary>
    /// Entry of the worklist of a sorting workstation, either of the list of items to store or of the list of items to remove.
    /// </summary>
    /// <example>
    /// { "type": "Sorting", "item": { "type": "Part", "id": "P-0001", "barcode": "4711000001", "quantity": 2 },
    /// "order": { "orderNumber": "10001234", "orderName": "Kitchen Miller" }, "sortingMode": "Remove", "quantity": 2, "quantityTotal": 2,
    /// "sortingState": "Placed", "storageLocations": [ { "locationId": "A-01", "name": "Shelf A-01" } ],
    /// "edgeKey": "ABS white 2 mm", "productionRouteKey": "Edgebanding - CNC" }
    /// </example>
    public class SortingWorklistEntry : WorklistEntry
    {
        /// <inheritdoc />
        [JsonProperty(Order = 0)]
        [DefaultValue(WorklistEntryType.Sorting)]
        public override WorklistEntryType Type { get; set; } = WorklistEntryType.Sorting;

        /// <summary>
        /// List of the sorting workstation the entry belongs to.
        /// </summary>
        /// <example>Remove</example>
        [JsonProperty(Order = 20)]
        public SortingMode SortingMode { get; set; }

        /// <summary>
        /// Quantity of the item to store (<see cref="Worklist.SortingMode.Store" />) or currently in storage
        /// (<see cref="Worklist.SortingMode.Remove" />).
        /// </summary>
        /// <example>2</example>
        [JsonProperty(Order = 21)]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        /// <summary>
        /// Total quantity of the item to sort. Only provided for <see cref="Worklist.SortingMode.Remove" />.
        /// </summary>
        /// <example>2</example>
        [JsonProperty(Order = 22)]
        [Range(0, int.MaxValue)]
        public int? QuantityTotal { get; set; }

        /// <summary>
        /// Sorting state of the item. Only provided for <see cref="Worklist.SortingMode.Remove" />.
        /// </summary>
        /// <example>Placed</example>
        [JsonProperty(Order = 23)]
        public SortingState? SortingState { get; set; }

        /// <summary>
        /// Storage locations (shelves) the item is stored in. <see cref="StorageLocation.LocationId" /> contains the shelf id and
        /// <see cref="StorageLocation.Name" /> the shelf name, if available.
        /// </summary>
        /// <example>[ { "locationId": "A-01", "name": "Shelf A-01" } ]</example>
        [JsonProperty(Order = 24)]
        public StorageLocation[]? StorageLocations { get; set; }

        /// <summary>
        /// Edge material key used to group items for sorting, if available.
        /// </summary>
        /// <example>ABS white 2 mm</example>
        [JsonProperty(Order = 25)]
        public string? EdgeKey { get; set; }

        /// <summary>
        /// Production route key used to group items for sorting, if available.
        /// </summary>
        /// <example>Edgebanding - CNC</example>
        [JsonProperty(Order = 26)]
        public string? ProductionRouteKey { get; set; }

        /// <summary>
        /// Quantity of the item that has already been reported as produced. Only provided for <see cref="Worklist.SortingMode.Store" />.
        /// </summary>
        /// <example>0</example>
        [JsonProperty(Order = 27)]
        [Range(0, int.MaxValue)]
        public int? ProducedQuantity { get; set; }

        /// <summary>
        /// Number of reworks captured for the item. Only provided for <see cref="Worklist.SortingMode.Store" />.
        /// </summary>
        /// <example>0</example>
        [JsonProperty(Order = 28)]
        [Range(0, int.MaxValue)]
        public int? QuantityOfReworks { get; set; }

        /// <summary>
        /// Production steps the item requires and the production state of the item in each step.
        /// </summary>
        [JsonProperty(Order = 29)]
        public ProductionPreconditions? Preconditions { get; set; }
    }
}
