#nullable enable
using HomagConnect.ProductionManager.Contracts.ProductionItems;

namespace HomagConnect.ProductionAssist.Contracts
{
    /// <summary>
    /// Provides asynchronous operations to retrieve production order items by item identifier or barcode and to list
    /// available workstations for non-archived orders.
    /// <see href="https://docs.homag.cloud/docs/en/productionassist-tutorial-first-steps">Learn more about productionAssist</see>.
    /// </summary>
    /// <remarks>All operations are read-only and return <c>null</c> when no matching data is
    /// available.</remarks>
    public interface IProductionAssistClient
    {
        /// <summary>
        /// Gets the <see cref="ProductionItemBase" /> for a given <see cref="ProductionItemBase.Id" /> id or
        /// <see cref="ProductionItemBase.Barcode" /> which belongs to any not archived order.
        /// </summary>
        /// <param name="identifier">The id or barcode of the order item.</param>
        /// <returns>The order item, or <c>null</c> if it is not found.</returns>
        Task<ProductionItemBase?> GetOrderItem(string identifier);

        /// <summary>
        /// Gets the <see cref="ProductionItemBase" />s for given <see cref="ProductionItemBase.Id" />s or
        /// <see cref="ProductionItemBase.Barcode" />s which belongs to any not archived order.
        /// </summary>
        /// <param name="identifiers">The ids or barcodes of the order items.</param>
        /// <returns>The order items, or <c>null</c> if none are found.</returns>
        Task<ProductionItemBase[]?> GetOrderItems(string[] identifiers);

        /// <summary>
        /// Retrieve the list all workstations.
        /// </summary>
        /// <returns>The workstations, or <c>null</c> if none are available.</returns>
        Task<IEnumerable<Workstation>?> GetWorkstations();

        /// <summary>
        /// Retrieve the worklist of a workstation, which means the entries shown in the table of the workstation in productionAssist.
        /// Depending on the workstation type, the entries are <see cref="Worklist.FeedbackWorklistEntry" />,
        /// <see cref="Worklist.SortingWorklistEntry" />, <see cref="Worklist.ReworkWorklistEntry" /> or <see cref="Worklist.CuttingWorklistEntry" />.
        /// Table settings, search and grouping of the user interface have no effect on the result.
        /// </summary>
        /// <param name="workstationId">Id of the workstation, see <see cref="GetWorkstations" />.</param>
        /// <param name="sortingMode">
        /// List of a sorting workstation to retrieve. Only relevant for sorting workstations.
        /// </param>
        /// <param name="take">Maximum number of entries to return. Must be greater than 0.</param>
        /// <param name="skip">Number of entries to skip for paging. Must not be negative.</param>
        /// <returns>The worklist entries, or <c>null</c> if none are available.</returns>
        Task<IEnumerable<Worklist.WorklistEntry>?> GetWorklist(Guid workstationId, Worklist.SortingMode? sortingMode = null, int take = 1000, int skip = 0);
    }
}