using System.Collections.ObjectModel;
using System.Diagnostics;

using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.CustomTables;

using Newtonsoft.Json;

namespace HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

/// <summary>
/// Request to replace all selections of a module attribute. Existing rows omitted from the request are removed.
/// </summary>
/// <example>
/// { "eTag": "version-1", "rows": [ { "rowId": "42", "cells": [ { "columnId": "value", "value": "WHITE" } ] }, { "cells": [ { "columnId": "value", "value": "BLUE" } ] } ] }
/// </example>
[DebuggerDisplay("Rows={Rows.Count}, ETag={ETag}")]
public class SetModuleAttributeSelectionDataRequest
{
    /// <summary>
    /// Version of the selection data on which the replacement is based. When supplied, the replacement is rejected if the
    /// saved rows have changed; an empty or omitted value skips the version check.
    /// </summary>
    [JsonProperty(Order = 10)]
    public string? ETag { get; set; }

    /// <summary>
    /// Complete replacement list of selections, with at most 10,000 rows. Keep existing row IDs to retain those rows;
    /// omit the row ID for a new selection.
    /// </summary>
    [JsonProperty(Order = 20)]
    public Collection<CustomTableRow> Rows { get; set; } = [];
}
