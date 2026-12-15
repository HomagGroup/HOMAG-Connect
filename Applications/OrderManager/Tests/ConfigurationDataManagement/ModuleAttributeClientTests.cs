using System.Net;
using System.Text;

using HomagConnect.Base.Contracts.Exceptions;
using HomagConnect.Base.TestBase.Attributes;
using HomagConnect.OrderManager.Client;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.CustomTables;
using HomagConnect.OrderManager.Contracts.ConfigurationDataManagement.ModuleAttributes;

using Newtonsoft.Json.Linq;

namespace HomagConnect.OrderManager.Tests.ConfigurationDataManagement;

[TestClass]
[UnitTest("OrderManager.ConfigurationDataManagement")]
public sealed class ModuleAttributeClientTests
{
    private const string BaseRoute = "https://connect.example.com/api/orderManager/configurationDataManagement/libraries/my%20lib%3F%23/moduleAttributes";

    [TestMethod]
    public async Task GetModuleAttributes_EscapesLibraryAndReadsOverview()
    {
        var handler = new StubHandler(HttpStatusCode.OK, "[{\"id\":\"mod_Color\",\"name\":\"Color\",\"description\":\"Colors\"}]");
        var result = (await CreateClient(handler).GetModuleAttributes("my lib?#")).Single();

        Assert.AreEqual(HttpMethod.Get, handler.Method);
        Assert.AreEqual(BaseRoute, handler.Uri);
        Assert.AreEqual("mod_Color", result.Id);
        Assert.AreEqual("Color", result.Name);
        Assert.AreEqual("Colors", result.Description);
    }

    [TestMethod]
    public async Task GetModuleAttributes_NullResponse_ReturnsEmpty()
    {
        var handler = new StubHandler(HttpStatusCode.OK, "null");
        Assert.IsEmpty(await CreateClient(handler).GetModuleAttributes("my lib?#"));
    }

    [TestMethod]
    public async Task GetStructure_EscapesAttributeAndReadsColumns()
    {
        var handler = new StubHandler(HttpStatusCode.OK, "{\"attributeId\":\"mod/Color\",\"name\":\"Color\",\"columns\":[{\"id\":\"value\",\"name\":\"Value\",\"type\":\"Text\",\"isInput\":true}],\"eTag\":\"structure-v1\"}");
        var result = await CreateClient(handler).GetModuleAttributeSelectionStructure("my lib?#", "mod/Color");

        Assert.AreEqual(HttpMethod.Get, handler.Method);
        Assert.AreEqual(BaseRoute + "/mod%2FColor/selections/structure", handler.Uri);
        Assert.IsNotNull(result);
        Assert.AreEqual("mod/Color", result.AttributeId);
        Assert.AreEqual("value", result.Columns.Single().Id);
        Assert.AreEqual(CustomTableColumnType.Text, result.Columns.Single().Type);
        Assert.IsTrue(result.Columns.Single().IsInput);
        Assert.AreEqual("structure-v1", result.ETag);
    }

    [TestMethod]
    public async Task GetData_ReadsRowsAndRowsVersion()
    {
        var handler = new StubHandler(HttpStatusCode.OK, "{\"attributeId\":\"mod/Color\",\"rows\":[{\"rowId\":\"42\",\"cells\":[{\"columnId\":\"value\",\"value\":\"WHITE\"}]}],\"eTag\":\"rows-v1\"}");
        var result = await CreateClient(handler).GetModuleAttributeSelectionData("my lib?#", "mod/Color");

        Assert.AreEqual(HttpMethod.Get, handler.Method);
        Assert.AreEqual(BaseRoute + "/mod%2FColor/selections/data", handler.Uri);
        Assert.IsNotNull(result);
        Assert.AreEqual("mod/Color", result.AttributeId);
        Assert.AreEqual("rows-v1", result.ETag);
        Assert.AreEqual("42", result.Rows.Single().RowId);
        Assert.AreEqual("WHITE", result.Rows.Single().Cells.Single().Value);
    }

    [TestMethod]
    public async Task SetData_SendsCompleteReplacementAndReadsValidationFailure()
    {
        var handler = new StubHandler(HttpStatusCode.OK, "{\"succeeded\":false,\"message\":\"Invalid\",\"invalidRows\":[{\"rowId\":\"42\",\"cells\":[{\"columnId\":\"value\",\"value\":\"bad\",\"isValid\":false,\"message\":\"Invalid value\"}]}]}");
        var request = new SetModuleAttributeSelectionDataRequest
        {
            ETag = "rows-v1",
            Rows =
            [
                new CustomTableRow { RowId = "42", Cells = [new CustomTableCell { ColumnId = "value", Value = "bad" }] },
                new CustomTableRow { Cells = [new CustomTableCell { ColumnId = "value", Value = "BLUE" }] }
            ]
        };
        var result = await CreateClient(handler).SetModuleAttributeSelectionData("my lib?#", "mod/Color", request);

        Assert.AreEqual(HttpMethod.Put, handler.Method);
        Assert.AreEqual(BaseRoute + "/mod%2FColor/selections/data", handler.Uri);
        Assert.AreEqual("application/json", handler.MediaType);
        var body = JObject.Parse(handler.Body!);
        Assert.AreEqual("rows-v1", (string?)body["eTag"]);
        Assert.AreEqual("42", (string?)body["rows"]?[0]?["rowId"]);
        Assert.IsNull(body["rows"]?[1]?["rowId"]);
        Assert.AreEqual("BLUE", (string?)body["rows"]?[1]?["cells"]?[0]?["value"]);
        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual("Invalid", result.Message);
        Assert.AreEqual("42", result.InvalidRows.Single().RowId);
        Assert.AreEqual("Invalid value", result.InvalidRows.Single().Cells.Single().Message);
    }

    [TestMethod]
    public async Task SetData_EmptyVersionAndRows_CanReplaceWithEmptySelection()
    {
        var handler = new StubHandler(HttpStatusCode.OK, "{\"succeeded\":true,\"invalidRows\":[]}");
        var result = await CreateClient(handler).SetModuleAttributeSelectionData("lib", "color", new SetModuleAttributeSelectionDataRequest { ETag = "" });

        var body = JObject.Parse(handler.Body!);
        Assert.AreEqual("", (string?)body["eTag"]);
        Assert.AreEqual(0, ((JArray)body["rows"]!).Count);
        Assert.IsTrue(result.Succeeded);
        Assert.IsEmpty(result.InvalidRows);
    }

    [TestMethod]
    public async Task GetData_NullResponse_ReturnsNull()
    {
        var handler = new StubHandler(HttpStatusCode.OK, "null");
        Assert.IsNull(await CreateClient(handler).GetModuleAttributeSelectionData("lib", "color"));
    }

    [TestMethod]
    public async Task GetData_NotFound_PropagatesProblemDetails()
    {
        var handler = new StubHandler(HttpStatusCode.NotFound, "{\"type\":\"ProblemDetailsException\",\"title\":\"Not found\",\"status\":404}", "application/problem+json");
        var exception = await Assert.ThrowsExactlyAsync<ProblemDetailsException>(() => CreateClient(handler).GetModuleAttributeSelectionData("lib", "missing"));
        Assert.AreEqual("Not found", exception.Title);
    }

    private static IConfigurationDataManagementClient CreateClient(HttpMessageHandler handler) =>
        new ConfigurationDataManagementClient(new HttpClient(handler) { BaseAddress = new Uri("https://connect.example.com") });

    private sealed class StubHandler(HttpStatusCode status, string content, string mediaType = "application/json") : HttpMessageHandler
    {
        public HttpMethod? Method { get; private set; }
        public string? Uri { get; private set; }
        public string? MediaType { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Method = request.Method;
            Uri = request.RequestUri!.AbsoluteUri;
            MediaType = request.Content?.Headers.ContentType?.MediaType;
            Body = request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(status) { Content = new StringContent(content, Encoding.UTF8, mediaType) };
        }
    }
}
