# Read material data

With the HOMAG Connect materialManager boards client, material data can be retrieved from materialManager for further programmatic evaluation.

The samples are available in [MaterialManagerReadMaterialResultsSamples.cs](https://github.com/HomagGroup/HOMAG-Connect/blob/main/Applications/MaterialManager/Samples/Read/Materials/MaterialManagerReadMaterialResultsSamples.cs).

## GetMaterials

<strong>Example:</strong>

```csharp
var client = new MaterialManagerClientMaterialBoards(subscriptionId, authorizationKey);

// Retrieve the first 10 materials, skipping none:
var materials = await client.GetMaterials(take: 10, skip: 0);

foreach (var material in materials)
{
    Console.WriteLine($"Code: {material.Code}, Name: {string.Join(", ", material.ProductName)}");
}
```

```csharp
var client = new MaterialManagerClientMaterialBoards(subscriptionId, authorizationKey);

// Retrieve the materials changed within the last 7 days:
var materials = await client.GetMaterials(DateTimeOffset.UtcNow.AddDays(-7), take: 10);
```

## GetMaterialsByMaterialCodes

```csharp
var client = new MaterialManagerClientMaterialBoards(subscriptionId, authorizationKey);

// Define the materialCodes you want to retrieve data for in a list:
var materials = await client.GetMaterialsByMaterialCodes(["MAT-001-19", "MAT-002-19"]);
```

## GetBoardMaterials

```csharp
var client = new MaterialManagerClientMaterialBoards(subscriptionId, authorizationKey);

// Retrieve the first 10 board materials:
var boardMaterials = await client.GetBoardMaterials(take: 10, skip: 0);

// Retrieve the first 10 board materials including details:
var boardMaterialsDetails = await client.GetBoardMaterialsIncludingDetails(take: 10, skip: 0);
```

## GetBoardMaterialsByMaterialCodes

```csharp
var client = new MaterialManagerClientMaterialBoards(subscriptionId, authorizationKey);

// Define the materialCodes you want to retrieve data for in a list:
var boardMaterials = await client.GetBoardMaterialsByMaterialCodes(["MAT-001-19", "MAT-002-19"]);
var boardMaterialsDetails = await client.GetBoardMaterialsByMaterialCodesIncludingDetails(["MAT-001-19", "MAT-002-19"]);
```
