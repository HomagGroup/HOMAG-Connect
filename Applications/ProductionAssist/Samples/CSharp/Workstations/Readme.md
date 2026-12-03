# Access data using the HOMAG Connect Client

### 1. Get Workstations
With the HOMAG Connect Client, the workstations can be retrieved from productionAssist for further programmatic evaluation.

<strong>Example:</strong>

```c#
// Create new instance of the productionAssist client:
  var client = new ProductionAssistClient(subscriptionId, authorizationKey);

// Get the data
  var workstations = await client.GetWorkstations();

// Use the retrieved data
  workstations.Trace();

  Assert.IsTrue(workstations.Any());

  var workstationsNames = workstations.Select(x => x.DisplayName).ToList();
  workstationsNames.Trace(nameof(workstationsNames));
``` 

The response is a list of [Workstation](../../../Contracts/Workstation.cs) which exposes basic information about the workstation
The sample code can be found at [ProductionAssist Samples ](../../../Samples/CSharp/ProductionAssistSamples.cs).


### 2. Get the worklist of a workstation
The worklist contains the entries shown in the table of a productionAssist workstation. Each entry contains the complete production item (`Item`, for example a part or an assembly group), a reference to its order, and the workstation-specific values. Table settings, search and grouping of the user interface have no effect on the result.

<strong>Parameters:</strong>

| Parameter | Description |
|---|---|
| `workstationId` | Id of the workstation, see `GetWorkstations`. |
| `sortingMode` | Only for sorting workstations: `Store` or `Remove` list. |
| `take` / `skip` | Paging; `take` must be greater than 0, `skip` must not be negative. Defaults: 1000 / 0. |

<strong>Example:</strong>

```c#
var worklist = await client.GetWorklist(workstationId, SortingMode.Remove, take: 100, skip: 0);

foreach (var entry in worklist ?? [])
{
    if (entry is SortingWorklistEntry sorting)
    {
        Console.WriteLine($"{sorting.Item.Id}: {sorting.Quantity}/{sorting.QuantityTotal} {sorting.SortingState}");
    }
}
```

The entry type depends on the workstation type:

| `Type` | Contract | Workstation-specific properties |
|---|---|---|
| `Feedback` | [FeedbackWorklistEntry](https://github.com/HomagGroup/HOMAG-Connect/blob/main/Applications/ProductionAssist/Contracts/Worklist/FeedbackWorklistEntry.cs) | RemainingQuantity, ProducedQuantity, QuantityOfReworks, AllChildrenCompleted, Preconditions |
| `Sorting` | [SortingWorklistEntry](https://github.com/HomagGroup/HOMAG-Connect/blob/main/Applications/ProductionAssist/Contracts/Worklist/SortingWorklistEntry.cs) | SortingMode, Quantity, QuantityTotal, SortingState, StorageLocations, EdgeKey, ProductionRouteKey, ProducedQuantity, QuantityOfReworks, Preconditions |
| `Rework` | [ReworkWorklistEntry](https://github.com/HomagGroup/HOMAG-Connect/blob/main/Applications/ProductionAssist/Contracts/Worklist/ReworkWorklistEntry.cs) | ReworkId, QuantityOfReworks, State, CapturedAt, Category, Reason, LastWorkstationGroup |
| `Cutting` / `Nesting` | [CuttingWorklistEntry](https://github.com/HomagGroup/HOMAG-Connect/blob/main/Applications/ProductionAssist/Contracts/Worklist/CuttingWorklistEntry.cs) | JobId, PatternId, PatternIndex, CuttingState, PartSequence, BoardCode, CuttingQuantity, CuttingQuantityTotal, StripName |

All entries share the properties of [WorklistEntry](https://github.com/HomagGroup/HOMAG-Connect/blob/main/Applications/ProductionAssist/Contracts/Worklist/WorklistEntry.cs): Item (the complete [production item](https://github.com/HomagGroup/HOMAG-Connect/blob/main/Applications/ProductionManager/Contracts/ProductionItems/ProductionItemBase.cs)), Order (the complete [order](https://github.com/HomagGroup/HOMAG-Connect/blob/main/Applications/ProductionManager/Contracts/Orders/Order.cs) without its items) and LastFeedbackWorkstationId. Together they cover every column that can be shown in the workstation table, including columns hidden by default. Custom columns are not included.
