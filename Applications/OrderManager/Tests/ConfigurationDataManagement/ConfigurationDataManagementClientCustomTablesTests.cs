using System.Net;

using HomagConnect.Base.Contracts.Exceptions;
using HomagConnect.Base.TestBase.Attributes;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.CustomTables;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HomagConnect.OrderManager.Tests.ConfigurationDataManagement
{
    [TestClass]
    [UnitTest("OrderManager.ConfigurationDataManagement")]
    public sealed class ConfigurationDataManagementClientCustomTablesTests
    {
        private const string _BaseRoute = "https://connect.example.com/api/orderManager/configurationDataManagement/libraries/my%20lib/customTables";

        public TestContext TestContext { get; set; } = null!;

        [TestMethod]
        public async Task GetCustomTables_SendsGetWithEscapedLibrary_ReturnsOverview()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK, "[{\"id\":\"ct1\",\"name\":\"Colors\",\"description\":\"All colors\"}]");
            var client = handler.CreateClient();

            // Act
            var result = (await client.GetCustomTables("my lib")).Single();

            // Assert
            Assert.IsNotNull(handler.Request);
            Assert.AreEqual(HttpMethod.Get, handler.Request.Method);
            Assert.AreEqual(_BaseRoute, handler.Request.RequestUri!.AbsoluteUri);
            Assert.AreEqual("ct1", result.Id);
            Assert.AreEqual("Colors", result.Name);
            Assert.AreEqual("All colors", result.Description);
        }

        [TestMethod]
        public async Task GetCustomTables_NullResponse_ReturnsEmpty()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK, "null");
            var client = handler.CreateClient();

            // Act
            var result = await client.GetCustomTables("lib");

            // Assert
            Assert.IsEmpty(result);
        }

        [TestMethod]
        public async Task GetCustomTableStructure_SendsGetWithEscapedValues_ReturnsColumns()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK, "{\"customTableId\":\"table/1\",\"name\":\"Colors\",\"columns\":[{\"id\":\"value\",\"name\":\"Value\",\"type\":\"Text\",\"isInput\":true}],\"allInputEntriesMustBeUnique\":true,\"eTag\":\"structure-v1\"}");
            var client = handler.CreateClient();

            // Act
            var result = await client.GetCustomTableStructure("my lib", "table/1");

            // Assert
            Assert.IsNotNull(handler.Request);
            Assert.AreEqual(HttpMethod.Get, handler.Request.Method);
            Assert.AreEqual(_BaseRoute + "/table%2F1/structure", handler.Request.RequestUri!.AbsoluteUri);
            Assert.IsNotNull(result);
            Assert.AreEqual("table/1", result.CustomTableId);
            Assert.AreEqual("value", result.Columns.Single().Id);
            Assert.AreEqual(CustomTableColumnType.Text, result.Columns.Single().Type);
            Assert.IsTrue(result.Columns.Single().IsInput);
            Assert.IsTrue(result.AllInputEntriesMustBeUnique);
            Assert.AreEqual("structure-v1", result.ETag);
        }

        [TestMethod]
        public async Task GetCustomTableData_SendsGetWithEscapedValues_ReturnsRows()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK, "{\"customTableId\":\"table/1\",\"rows\":[{\"rowId\":\"42\",\"cells\":[{\"columnId\":\"value\",\"value\":\"WHITE\"}]}],\"eTag\":\"rows-v1\"}");
            var client = handler.CreateClient();

            // Act
            var result = await client.GetCustomTableData("my lib", "table/1");

            // Assert
            Assert.IsNotNull(handler.Request);
            Assert.AreEqual(HttpMethod.Get, handler.Request.Method);
            Assert.AreEqual(_BaseRoute + "/table%2F1/data", handler.Request.RequestUri!.AbsoluteUri);
            Assert.IsNotNull(result);
            Assert.AreEqual("table/1", result.CustomTableId);
            Assert.AreEqual("rows-v1", result.ETag);
            Assert.AreEqual("42", result.Rows.Single().RowId);
            Assert.AreEqual("WHITE", result.Rows.Single().Cells.Single().Value);
        }

        [TestMethod]
        public async Task GetCustomTableData_NotFound_Throws()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.NotFound, "{\"type\":\"ProblemDetailsException\",\"title\":\"Not found\",\"status\":404}", "application/problem+json");
            var client = handler.CreateClient();

            // Act
            var exception = await Assert.ThrowsExactlyAsync<ProblemDetailsException>(() => client.GetCustomTableData("lib", "missing"));

            // Assert
            Assert.AreEqual("Not found", exception.Title);
        }

        [TestMethod]
        public async Task SetCustomTableData_SendsPutWithRequestBody_ReturnsResult()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK, "{\"succeeded\":false,\"message\":\"Invalid\",\"invalidRows\":[{\"rowId\":\"42\",\"cells\":[{\"columnId\":\"value\",\"value\":\"bad\",\"isValid\":false,\"message\":\"Invalid value\"}]}]}");
            var client = handler.CreateClient();
            var request = new SetCustomTableDataRequest
            {
                ETag = "rows-v1",
                Rows =
                [
                    new CustomTableRow { RowId = "42", Cells = [new CustomTableCell { ColumnId = "value", Value = "bad" }] },
                    new CustomTableRow { Cells = [new CustomTableCell { ColumnId = "value", Value = "BLUE" }] }
                ]
            };

            // Act
            var result = await client.SetCustomTableData("my lib", "table/1", request);

            // Assert
            Assert.IsNotNull(handler.Request);
            Assert.AreEqual(HttpMethod.Put, handler.Request.Method);
            Assert.AreEqual(_BaseRoute + "/table%2F1/data", handler.Request.RequestUri!.AbsoluteUri);
            var body = JObject.Parse(handler.Body!);
            Assert.AreEqual("rows-v1", (string?)body["eTag"]);
            Assert.AreEqual("42", (string?)body["rows"]?[0]?["rowId"]);
            Assert.AreEqual("BLUE", (string?)body["rows"]?[1]?["cells"]?[0]?["value"]);
            Assert.IsFalse(result.Succeeded);
            Assert.AreEqual("Invalid", result.Message);
            Assert.AreEqual("42", result.InvalidRows.Single().RowId);
            Assert.AreEqual("Invalid value", result.InvalidRows.Single().Cells.Single().Message);
        }

        [TestMethod]
        public async Task StartCustomTableSync_SendsPostWithEscapedValues_ReturnsResult()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK, "{\"State\":\"Queued\",\"CorrelationId\":\"c1\"}");
            var client = handler.CreateClient();

            // Act
            var result = await client.StartCustomTableSync("my lib", "table/1");

            // Assert
            Assert.IsNotNull(handler.Request);
            Assert.AreEqual(HttpMethod.Post, handler.Request.Method);
            Assert.AreEqual("https://connect.example.com/api/orderManager/configurationDataManagement/libraries/my%20lib/customTables/table%2F1/sync", handler.Request.RequestUri!.AbsoluteUri);
            Assert.AreEqual(CustomTableSyncState.Queued, result.State);
            Assert.AreEqual("c1", result.CorrelationId);
        }

        [TestMethod]
        public async Task StartCustomTableSync_StateError_DoesNotThrow()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK, "{\"State\":\"Error\",\"ErrorTexts\":[\"Not linked\"]}");
            var client = handler.CreateClient();

            // Act
            var result = await client.StartCustomTableSync("lib", "table");

            // Assert
            Assert.AreEqual(CustomTableSyncState.Error, result.State);
            Assert.AreEqual(string.Empty, result.CorrelationId);
            Assert.HasCount(1, result.ErrorTexts);
            Assert.AreEqual("Not linked", result.ErrorTexts[0]);
        }

        [TestMethod]
        public async Task StartCustomTableSync_ProblemDetails_Throws()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.NotFound, "{\"type\":\"ProblemDetailsException\",\"title\":\"Library not found\",\"status\":404}", "application/problem+json");
            var client = handler.CreateClient();

            // Act
            var exception = await Assert.ThrowsExactlyAsync<ProblemDetailsException>(() => client.StartCustomTableSync("unknown", "table"));

            // Assert
            Assert.AreEqual("Library not found", exception.Title);
        }

        [TestMethod]
        public async Task GetCustomTableSyncState_SendsGetWithEscapedValue_ReturnsStateData()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK, "{\"State\":\"Succeeded\",\"CorrelationId\":\"c/1\",\"LibraryId\":\"lib\",\"CustomTableId\":\"ct\",\"DataSource\":\"Edgebands\",\"Progress\":100,\"ProgressInfo\":\"Done\",\"ErrorTexts\":[],\"WarningTexts\":[\"w\"]}");
            var client = handler.CreateClient();

            // Act
            var result = await client.GetCustomTableSyncState("my lib", "table/1", "c/1");

            // Assert
            Assert.IsNotNull(handler.Request);
            Assert.AreEqual(HttpMethod.Get, handler.Request.Method);
            Assert.AreEqual("https://connect.example.com/api/orderManager/configurationDataManagement/libraries/my%20lib/customTables/table%2F1/sync/c%2F1", handler.Request.RequestUri!.AbsoluteUri);
            Assert.IsNotNull(result);
            Assert.AreEqual(CustomTableSyncState.Succeeded, result.State);
            Assert.AreEqual(CustomTableSyncDataSource.Edgebands, result.DataSource);
            Assert.AreEqual(100d, result.Progress);
            Assert.HasCount(1, result.WarningTexts);
        }

        [TestMethod]
        public async Task GetCustomTableSyncState_NotFound_ReturnsNull()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.NotFound, "{\"type\":\"ProblemDetailsException\",\"title\":\"Not found\",\"status\":404}", "application/problem+json");
            var client = handler.CreateClient();

            // Act
            var result = await client.GetCustomTableSyncState("lib", "table", "unknown");

            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task GetCustomTableSyncState_ServerError_Throws()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.InternalServerError, "{\"type\":\"ProblemDetailsException\",\"title\":\"Server error\",\"status\":500}", "application/problem+json");
            var client = handler.CreateClient();

            // Act
            var exception = await Assert.ThrowsExactlyAsync<ProblemDetailsException>(() => client.GetCustomTableSyncState("lib", "table", "c1"));

            // Assert
            Assert.AreEqual("Server error", exception.Title);
        }

        [TestMethod]
        public void CustomTableSyncState_ContainsExpectedValues()
        {
            // Arrange
            string[] expected = ["Unknown", "Queued", "Started", "Succeeded", "Error", "Aborted"];

            // Act
            var names = Enum.GetNames<CustomTableSyncState>();

            // Assert
            CollectionAssert.AreEqual(expected, names);
        }

        [TestMethod]
        public void CustomTableSyncDataSource_ContainsExpectedValues()
        {
            // Arrange
            string[] expected = ["Default", "Textures", "Boards", "Edgebands", "Hardware"];

            // Act
            var names = Enum.GetNames<CustomTableSyncDataSource>();

            // Assert
            CollectionAssert.AreEqual(expected, names);
        }

        [TestMethod]
        public void Deserialize_CustomTableSyncStateData_ReadsEnumByName()
        {
            // Arrange
            const string json = "{\"State\":\"Error\",\"CorrelationId\":\"\",\"ErrorTexts\":[\"Not linked\"]}";

            // Act
            var result = JsonConvert.DeserializeObject<CustomTableSyncStateData>(json);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(CustomTableSyncState.Error, result.State);
            Assert.AreEqual(string.Empty, result.CorrelationId);
            Assert.HasCount(1, result.ErrorTexts);
            Assert.AreEqual("Not linked", result.ErrorTexts[0]);
        }

        [TestMethod]
        public void Deserialize_CustomTableSyncStateData_UnknownState_MapsToUnknown()
        {
            // Arrange
            const string json = "{\"State\":\"SomethingNew\"}";

            // Act
            var result = JsonConvert.DeserializeObject<CustomTableSyncStateData>(json);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(CustomTableSyncState.Unknown, result.State);
        }

        [TestMethod]
        public void Serialize_CustomTableSyncStateData_ContainsOnlyPublicFields()
        {
            // Arrange
            var data = new CustomTableSyncStateData
            {
                Created = new DateTimeOffset(2026, 11, 5, 10, 0, 0, TimeSpan.Zero),
                State = CustomTableSyncState.Started,
                CorrelationId = "c1",
                LibraryId = "lib",
                CustomTableId = "ct",
                DataSource = CustomTableSyncDataSource.Boards,
                Progress = 50,
                ProgressInfo = "Half way",
                ErrorTexts = ["e"],
                WarningTexts = ["w"]
            };
            string[] expected = ["Created", "State", "CorrelationId", "LibraryId", "CustomTableId", "DataSource", "Progress", "ProgressInfo", "ErrorTexts", "WarningTexts"];

            // Act
            var json = JObject.Parse(JsonConvert.SerializeObject(data));
            var names = json.Properties().Select(p => p.Name).ToArray();

            // Assert
            CollectionAssert.AreEqual(expected, names);
            Assert.AreEqual("Started", (string?)json["State"]);
            Assert.AreEqual("Boards", (string?)json["DataSource"]);
        }

        [TestMethod]
        public void Deserialize_CustomTableSyncStateData_WithoutOptionalValues_UsesDefaults()
        {
            // Arrange
            const string json = "{\"State\":\"Queued\",\"CorrelationId\":\"c1\"}";

            // Act
            var result = JsonConvert.DeserializeObject<CustomTableSyncStateData>(json);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(CustomTableSyncState.Queued, result.State);
            Assert.IsNull(result.LibraryId);
            Assert.IsNull(result.CustomTableId);
            Assert.AreEqual(CustomTableSyncDataSource.Default, result.DataSource);
            Assert.IsEmpty(result.ErrorTexts);
            Assert.IsEmpty(result.WarningTexts);
        }
    }
}
