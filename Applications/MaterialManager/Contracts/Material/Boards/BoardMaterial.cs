using System.ComponentModel.DataAnnotations;

using HomagConnect.MaterialManager.Contracts.Material.Base;
using HomagConnect.MaterialManager.Contracts.Material.Boards.Enumerations;

using Newtonsoft.Json;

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
public class BoardMaterial
{
    /// <summary>
    /// Code identifying the shared material, distinct from the codes of its individual board formats.
    /// </summary>
    /// <example>MAT-001-19</example>
    [Display(ResourceType = typeof(Resources), Name = nameof(Resources.MaterialProperties_Code))]
    [JsonProperty(Order = 1)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Base material shared by the board types in this group.
    /// </summary>
    /// <example>Chipboard</example>
    [Display(ResourceType = typeof(Resources), Name = nameof(Resources.MaterialProperties_MaterialCategory))]
    [JsonProperty(Order = 2)]
    public BoardMaterialCategory MaterialCategory { get; set; }

    /// <summary>
    /// Thickness measurement with an optional tolerance and its own unit system.
    /// <para>Unit for <see cref="HomagConnect.Base.Contracts.Enumerations.UnitSystem.Metric" />: mm.</para>
    /// <para>Unit for <see cref="HomagConnect.Base.Contracts.Enumerations.UnitSystem.Imperial" />: inch.</para>
    /// </summary>
    /// <example>{ "value": 19.0, "unitSystem": "Metric" }</example>
    [Display(ResourceType = typeof(Resources), Name = nameof(Resources.MaterialProperties_Thickness))]
    [JsonProperty(Order = 3)]
    public DoubleValue Thickness { get; set; } = new DoubleValue(null);

    /// <summary>
    /// Whether this material has a grain direction that affects part orientation.
    /// </summary>
    /// <example>true</example>
    [JsonProperty(Order = 4)]
    public bool HasGrain { get; set; }

    /// <summary>
    /// Surface coating shared by the board types belonging to this material.
    /// </summary>
    /// <example>MelamineThermoset</example>
    [Display(ResourceType = typeof(Resources), Name = nameof(Resources.MaterialProperties_CoatingCategory))]
    [JsonProperty(Order = 5)]
    public CoatingCategory CoatingCategory { get; set; }

    /// <summary>
    /// Image used to help identify the shared material.
    /// </summary>
    /// <example>https://example.com/materials/MAT-001-19.png</example>
    [JsonProperty(Order = 7)]
    public Uri? Thumbnail { get; set; }
}
