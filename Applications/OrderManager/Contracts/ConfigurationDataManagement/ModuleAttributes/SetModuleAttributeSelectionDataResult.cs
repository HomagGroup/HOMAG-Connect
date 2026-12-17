using System.Collections.ObjectModel;
using System.Diagnostics;

using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.CustomTables;

using Newtonsoft.Json;

namespace HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

/// <summary>Result of replacing the selection rows of a module attribute.</summary>
/// <example>
/// { "succeeded": false, "message": "Validation failed.", "invalidRows": [ { "rowId": "42", "cells": [ { "columnId": "value", "value": "bad", "isValid": false, "message": "Invalid value." } ] } ] }
/// </example>
[DebuggerDisplay("Succeeded={Succeeded}, InvalidRows={InvalidRows.Count}")]
public class SetModuleAttributeSelectionDataResult
{
    /// <summary>Whether the replacement succeeded. If false, no changes were persisted.</summary>
    [JsonProperty(Order = 10)]
    public bool Succeeded { get; set; }

    /// <summary>Optional explanation of a failed replacement.</summary>
    [JsonProperty(Order = 20)]
    public string? Message { get; set; }

    /// <summary>Rows that failed validation, with per-cell results.</summary>
    [JsonProperty(Order = 30)]
    public Collection<CustomTableRowValidationResult> InvalidRows { get; set; } = [];
}
