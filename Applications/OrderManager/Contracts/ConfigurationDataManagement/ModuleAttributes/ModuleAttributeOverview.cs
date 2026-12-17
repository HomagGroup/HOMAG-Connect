using System.Diagnostics;

using Newtonsoft.Json;

namespace HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

/// <summary>Overview of a module attribute in a library.</summary>
/// <example>
/// { "id": "mod_Color", "name": "Color", "description": "Available colors" }
/// </example>
[DebuggerDisplay("Id={Id}, Name={Name}")]
public class ModuleAttributeOverview
{
    /// <summary>Id of the module attribute.</summary>
    [JsonProperty(Order = 10)]
    public string Id { get; set; } = null!;

    /// <summary>Name of the module attribute.</summary>
    [JsonProperty(Order = 20)]
    public string Name { get; set; } = null!;

    /// <summary>Optional description of the module attribute.</summary>
    [JsonProperty(Order = 30)]
    public string? Description { get; set; }
}
