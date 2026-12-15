using System.Collections.ObjectModel;
using System.Diagnostics;

using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.CustomTables;

using Newtonsoft.Json;

namespace HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

/// <summary>Complete selection rows of a module attribute and their version.</summary>
/// <example>
/// { "attributeId": "mod_Color", "rows": [ { "rowId": "42", "cells": [ { "columnId": "value", "value": "WHITE" } ] } ], "eTag": "rows-v1" }
/// </example>
[DebuggerDisplay("AttributeId={AttributeId}, Rows={Rows.Count}, ETag={ETag}")]
public class ModuleAttributeSelectionData
{
    /// <summary>Id of the module attribute.</summary>
    [JsonProperty(Order = 10)]
    public string AttributeId { get; set; } = null!;

    /// <summary>All selection rows.</summary>
    [JsonProperty(Order = 20)]
    public Collection<CustomTableRow> Rows { get; set; } = [];

    /// <summary>Version of the rows; pass it to <see cref="SetModuleAttributeSelectionDataRequest.ETag"/> for concurrency checking.</summary>
    [JsonProperty(Order = 30)]
    public string? ETag { get; set; }
}
