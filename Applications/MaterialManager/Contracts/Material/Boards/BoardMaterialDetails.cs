namespace HomagConnect.MaterialManager.Contracts.Material.Boards;

/// <summary>
/// A board material groups interchangeable board types that share core material characteristics, such as category and
/// surface coating.
/// <see href="https://docs.homag.cloud/docs/materialmanager-materialtypen-platten">Learn more about board materials</see>.
/// </summary>
/// <example>
/// {
/// "code": "MAT-001-19",
/// "materialCategory": "Chipboard",
/// "thickness": { "value": 19.0, "unitSystem": "Metric" },
/// "hasGrain": true,
/// "coatingCategory": "MelamineThermoset",
/// "standardQuality": "RawCut",
/// "decorName": [ "Oak" ],
/// "decorCode": [ "DCR-001" ],
/// "manufacturer": [ "Example Supplier" ],
/// "productName": [ "Oak sample board" ],
/// "unitSystem": "Metric"
/// }
/// </example>
public class BoardMaterialDetails : Material
{
}
