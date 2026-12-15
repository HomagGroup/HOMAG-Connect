using System.Collections.ObjectModel;
using System.Diagnostics;

using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.CustomTables;

using Newtonsoft.Json;

namespace HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

/// <summary>Column definitions of a module attribute's selections.</summary>
/// <example>
/// { "attributeId": "mod_Color", "name": "Color", "columns": [ { "id": "value", "name": "Value", "type": "Text", "isInput": true } ], "eTag": "structure-v1" }
/// </example>
[DebuggerDisplay("AttributeId={AttributeId}, Columns={Columns.Count}")]
public class ModuleAttributeSelectionStructure
{
    /// <summary>Id of the module attribute.</summary>
    [JsonProperty(Order = 10)]
    public string AttributeId { get; set; } = null!;

    /// <summary>Name of the module attribute, if supplied.</summary>
    [JsonProperty(Order = 20)]
    public string? Name { get; set; }

    /// <summary>Column definitions for the selection rows.</summary>
    [JsonProperty(Order = 30)]
    public Collection<CustomTableColumn> Columns { get; set; } = [];

    /// <summary>Version of the structure, if supplied.</summary>
    [JsonProperty(Order = 40)]
    public string? ETag { get; set; }
}
