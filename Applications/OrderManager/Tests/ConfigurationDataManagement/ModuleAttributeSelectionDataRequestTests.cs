using HomagConnect.Base.Contracts;
using HomagConnect.Base.TestBase.Attributes;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.CustomTables;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HomagConnect.OrderManager.Tests.ConfigurationDataManagement;

[TestClass]
[UnitTest("OrderManager.ConfigurationDataManagement")]
public sealed class ModuleAttributeSelectionDataRequestTests
{
    [TestMethod]
    public void Serialize_Request_IncludesVersionAndCompleteRows()
    {
        // Arrange
        var request = new SetModuleAttributeSelectionDataRequest
        {
            ETag = "version-1",
            Rows =
            [
                new CustomTableRow
                {
                    RowId = "42",
                    Cells = [new CustomTableCell { ColumnId = "value", Value = "WHITE" }]
                },
                new CustomTableRow
                {
                    Cells = [new CustomTableCell { ColumnId = "value", Value = "BLUE" }]
                }
            ]
        };

        // Act
        var json = JObject.Parse(JsonConvert.SerializeObject(request, SerializerSettings.Default));

        // Assert
        Assert.AreEqual("version-1", (string?)json["eTag"]);
        Assert.AreEqual("42", (string?)json["rows"]?[0]?["rowId"]);
        Assert.AreEqual("WHITE", (string?)json["rows"]?[0]?["cells"]?[0]?["value"]);
        Assert.IsNull(json["rows"]?[1]?["rowId"]);
        Assert.AreEqual("BLUE", (string?)json["rows"]?[1]?["cells"]?[0]?["value"]);
    }
}
