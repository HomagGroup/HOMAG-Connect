# Configuration data management (cDM)

With the HOMAG Connect Client, the custom tables and module attribute selections of a configuration data management (cDM) library can be read and written for further programmatic evaluation. Custom tables are used, for example, to drive order configurators with external master data.

The methods of the [IConfigurationDataManagementClient](../../../../Contracts/ConfigurationDataManagement/IConfigurationDataManagementClient.cs) are grouped by topic: the custom table methods are defined in [IConfigurationDataManagementClient.CustomTables.cs](../../../../Contracts/ConfigurationDataManagement/IConfigurationDataManagementClient.CustomTables.cs) and the module attribute methods in [IConfigurationDataManagementClient.ModuleAttributes.cs](../../../../Contracts/ConfigurationDataManagement/IConfigurationDataManagementClient.ModuleAttributes.cs).

#### Example GetLibraries

```c#
// Create new instance of the configurationDataManagement client:
var client = new ConfigurationDataManagementClient(subscriptionId, authorizationKey);

var libraries = await client.GetLibraries();
```

The response is a list of [LibraryOverview](../../../../Contracts/ConfigurationDataManagement/LibraryOverview.cs) which exposes the available cDM libraries.

#### Example GetCustomTables

```c#
var libraryId = "Default"; // the library name is its identifier

var customTables = await client.GetCustomTables(libraryId);
```

The response is a list of [CustomTableOverview](../../../../Contracts/ConfigurationDataManagement/CustomTables/CustomTableOverview.cs).

#### Example GetCustomTableStructure

```c#
var structure = await client.GetCustomTableStructure(libraryId, "MyCustomTable");
```

The response is a [CustomTableStructure](../../../../Contracts/ConfigurationDataManagement/CustomTables/CustomTableStructure.cs), which describes the column definitions of the custom table, including its `ETag`.

#### Example GetCustomTableData

```c#
var data = await client.GetCustomTableData(libraryId, "MyCustomTable");
```

The response is a [CustomTableData](../../../../Contracts/ConfigurationDataManagement/CustomTables/CustomTableData.cs), which contains the complete content (all rows) of the custom table, including its `ETag`.

#### Example SetCustomTableData

```c#
var request = new SetCustomTableDataRequest
{
	Rows =
	[
		new CustomTableRow
		{
			// RowId omitted => a new id is generated.
			Cells =
			[
				new CustomTableCell { ColumnId = "Name", Value = "Row 1" },
				new CustomTableCell { ColumnId = "Width", Value = "100" }
			]
		}
	]
};

var result = await client.SetCustomTableData(libraryId, "MyCustomTable", request);
```

`SetCustomTableData` replaces the complete content of the custom table in a single call; all existing rows that are not part of the request are removed. When `SetCustomTableDataRequest.ETag` is set, the change is only applied if the current content still matches it, so a concurrent change is not accidentally overwritten; otherwise the call fails and nothing is changed.

```c#
var current = await client.GetCustomTableData(libraryId, "MyCustomTable");

current.Rows.Add(new CustomTableRow
{
	Cells = new Collection<CustomTableCell>
	{
		new CustomTableCell { ColumnId = "Name", Value = "Added row" }
	}
});

var request = new SetCustomTableDataRequest
{
	ETag = current.ETag,
	Rows = current.Rows
};

var result = await client.SetCustomTableData(libraryId, "MyCustomTable", request);
```

#### Example GetModuleAttributes

```c#
var moduleAttributes = await client.GetModuleAttributes(libraryId);
```

The response is a list of [ModuleAttributeOverview](../../../../Contracts/ConfigurationDataManagement/ModuleAttributes/ModuleAttributeOverview.cs), e.g. `mod_Color`.

#### Example GetModuleAttributeSelectionStructure

```c#
var structure = await client.GetModuleAttributeSelectionStructure(libraryId, "mod_Color");
```

The response is a [ModuleAttributeSelectionStructure](../../../../Contracts/ConfigurationDataManagement/ModuleAttributes/ModuleAttributeSelectionStructure.cs) with the column definitions of the selections.

#### Example GetModuleAttributeSelectionData and SetModuleAttributeSelectionData

```c#
var current = await client.GetModuleAttributeSelectionData(libraryId, "mod_Color");

current.Rows.Add(new CustomTableRow
{
	// RowId omitted => a new id is generated.
	Cells =
	[
		new CustomTableCell { ColumnId = "value", Value = "NEWCOLOR" },
		new CustomTableCell { ColumnId = "name", Value = "New color" }
	]
});

var request = new SetModuleAttributeSelectionDataRequest
{
	ETag = current.ETag,
	Rows = current.Rows
};

var result = await client.SetModuleAttributeSelectionData(libraryId, "mod_Color", request);
```

`GetModuleAttributeSelectionData` returns a [ModuleAttributeSelectionData](../../../../Contracts/ConfigurationDataManagement/ModuleAttributes/ModuleAttributeSelectionData.cs) with all selection rows and their `ETag`. `SetModuleAttributeSelectionData` replaces all selections in a single call; rows that are not part of the request are removed, rows with a known `RowId` are kept and rows without a `RowId` are added. When `ETag` is set, the change is only applied if the selections are unchanged since the read. Business failures are reported as `Succeeded = false` with the affected `InvalidRows`.

#### Example SyncCustomTable

A custom table linked to materialManager can be synchronized with its materialManager data source. The synchronization runs asynchronously: `StartCustomTableSync` returns a [CustomTableSyncStateData](../../../../Contracts/ConfigurationDataManagement/CustomTables/CustomTableSyncStateData.cs) with a `CorrelationId`, which is used to query the progress with `GetCustomTableSyncState`.

```c#
var result = await client.StartCustomTableSync(libraryId, "MyCustomTable");
var correlationId = result.CorrelationId;

if (result.State == CustomTableSyncState.Error ||
	result.ErrorTexts.Count > 0 ||
	string.IsNullOrEmpty(correlationId))
{
	// The synchronization could not be started, e.g. the custom table is not linked to materialManager.
	return result;
}

using var cancellation = new CancellationTokenSource(TimeSpan.FromMinutes(1));
CustomTableSyncStateData? state;

do
{
	await Task.Delay(TimeSpan.FromSeconds(2), cancellation.Token);

	state = await client.GetCustomTableSyncState(libraryId, "MyCustomTable", correlationId);
}
while (state?.State is CustomTableSyncState.Queued or CustomTableSyncState.Started);
```

`StartCustomTableSync` does not throw when the synchronization could not be started; check `State` and `ErrorTexts` instead. `GetCustomTableSyncState` returns the same type with the [state](../../../../Contracts/ConfigurationDataManagement/CustomTables/CustomTableSyncState.cs), the progress (0-100) and the error and warning texts; it throws when the correlation id is unknown.

The sample code can be found at [OrderManager - Configuration data management sample](ConfigurationDataManagementSamples.cs).

If you want to use postman we also provide the cDM requests, including the module attribute requests, in the [postman collection](<../../../Postman/Homag Connect orderManager.postman_collection.json>).
