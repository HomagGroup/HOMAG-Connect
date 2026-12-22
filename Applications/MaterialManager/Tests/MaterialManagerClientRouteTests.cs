using System.Net;
using System.Text;

using HomagConnect.Base.TestBase.Attributes;
using HomagConnect.MaterialManager.Client;
using HomagConnect.MaterialManager.Contracts.Request;
using HomagConnect.MaterialManager.Contracts.Update;

using Shouldly;

namespace HomagConnect.MaterialManager.Tests;

[TestClass]
public class MaterialManagerClientRouteTests
{
    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task ListOverloadsWithoutTake_DoNotSendPagingParameters()
    {
        using var handler = new RequestCaptureHandler((_, _) => "[]");
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);

        await boards.GetBoardTypes();
        await boards.GetBoardTypesIncludingDetails(DateTimeOffset.UnixEpoch);
        await boards.GetBoardTypeAllocations();
        await edgebands.GetEdgebandTypes();
        await edgebands.GetEdgebandTypeAllocations();

        handler.Requests.Select(r => r.RequestUri!.PathAndQuery).ShouldBe(
        [
            "/api/materialManager/materials/boards",
            "/api/materialManager/materials/boards?changedSince=1970-01-01T00%3A00%3A00.0000000%2B00%3A00&includingDetails=true",
            "/api/materialManager/materials/boards/allocations",
            "/api/materialManager/materials/edgebands",
            "/api/materialManager/materials/edgebands/allocations"
        ]);
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task GetBoardTypeAllocationsByAllocationNames_WithOneRequest_SendsTakeAboveFormerLimit()
    {
        using var handler = new RequestCaptureHandler((_, _) => "[]");
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);

        await boards.GetBoardTypeAllocationsByAllocationNames(["ORDER-1"], 5000, 10);

        handler.Requests.Single().RequestUri!.Query.ShouldBe("?take=5000&skip=10&allocationName=ORDER-1");
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task GetBoardTypeAllocationsByAllocationNames_WithSeveralRequests_PagesTheCombinedResult()
    {
        using var handler = new RequestCaptureHandler((_, index) =>
            $"[{{\"boardCode\":\"BOARD-001\",\"name\":\"R{index}-A\"}},{{\"boardCode\":\"BOARD-001\",\"name\":\"R{index}-B\"}}]");
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var names = Enumerable.Range(0, 100).Select(i => $"ALLOCATION-{i:000}").ToList();

        var result = (await boards.GetBoardTypeAllocationsByAllocationNames(names, 2, 1))!.ToList();

        handler.Requests.Count.ShouldBe(2);
        handler.Requests.ShouldAllBe(r => !r.RequestUri!.Query.Contains("take=") && !r.RequestUri.Query.Contains("skip="));
        result.Select(a => a.Name).ShouldBe(["R0-B", "R1-A"]);
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task UpdateTypes_WithAndWithoutFiles_UseKeyedMultipartRoutes()
    {
        using var handler = new RequestCaptureHandler((_, _) => "{}");
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);

        await boards.UpdateBoardType("BOARD 001", new MaterialManagerUpdateBoardType(), []);
        await edgebands.UpdateEdgebandType("EDGE/001", new MaterialManagerUpdateEdgebandType(), []);
        await boards.UpdateBoardType("BOARD 001", new MaterialManagerUpdateBoardType());
        await edgebands.UpdateEdgebandType("EDGE/001", new MaterialManagerUpdateEdgebandType());

        handler.Requests.ShouldAllBe(request => request.Method == HttpMethod.Patch && request.RequestUri!.Query == string.Empty);
        handler.ContentTypes.ShouldAllBe(contentType => contentType == "multipart/form-data");
        handler.Requests.Select(request => request.RequestUri!.AbsolutePath).ShouldBe(
        [
            "/api/materialManager/materials/boards/BOARD%20001",
            "/api/materialManager/materials/edgebands/EDGE%2F001",
            "/api/materialManager/materials/boards/BOARD%20001",
            "/api/materialManager/materials/edgebands/EDGE%2F001"
        ]);
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task DeleteSingleTypes_UseKeyedRoutes()
    {
        using var handler = new RequestCaptureHandler((_, _) => string.Empty);
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);

        await boards.DeleteBoardType("BOARD 001");
        await edgebands.DeleteEdgebandType("EDGE/001");

        handler.Requests.ShouldAllBe(request => request.Method == HttpMethod.Delete && request.RequestUri!.Query == string.Empty);
        handler.Requests.Select(request => request.RequestUri!.AbsolutePath).ShouldBe(
        [
            "/api/materialManager/materials/boards/BOARD%20001",
            "/api/materialManager/materials/edgebands/EDGE%2F001"
        ]);
        await Should.ThrowAsync<ArgumentException>(() => boards.DeleteBoardType(" "));
        await Should.ThrowAsync<ArgumentException>(() => edgebands.DeleteEdgebandType(" "));
        handler.Requests.Count.ShouldBe(2);
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task CreateTypes_WithMultipartAndNullResponse_Throw()
    {
        using var handler = new RequestCaptureHandler((_, _) => "null");
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);

        var boardException = await Should.ThrowAsync<Exception>(() => boards.CreateBoardType(new MaterialManagerRequestBoardType
        {
            BoardCode = "BOARD-001",
            MaterialCode = "MAT-001",
            Length = 2800,
            Width = 2070,
            Thickness = 19
        }, []));
        var edgebandException = await Should.ThrowAsync<Exception>(() => edgebands.CreateEdgebandType(new MaterialManagerRequestEdgebandType
        {
            EdgebandCode = "EDGE-001",
            Height = 23,
            Thickness = 0.8
        }, []));

        boardException.Message.ShouldBe("The returned object is not of type BoardType");
        edgebandException.Message.ShouldBe("The returned object is not of type EdgebandType");
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task GetEdgebandTypeAllocation_WhenNotFound_ThrowsKeyNotFoundException()
    {
        using var handler = new RequestCaptureHandler((_, _) => "[]");
        using var httpClient = CreateHttpClient(handler);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);

        await Should.ThrowAsync<KeyNotFoundException>(() => edgebands.GetEdgebandTypeAllocation("ORDER-1", "CUSTOMER-1", "PROJECT-1", "EDGE-001"));
    }

    private static HttpClient CreateHttpClient(HttpMessageHandler handler)
    {
        return new HttpClient(handler) { BaseAddress = new Uri("https://connect.example.com/") };
    }

    private sealed class RequestCaptureHandler(Func<HttpRequestMessage, int, string> respond) : HttpMessageHandler
    {
        public List<(HttpMethod Method, Uri? RequestUri)> Requests { get; } = [];

        public List<string?> ContentTypes { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = respond(request, Requests.Count);
            Requests.Add((request.Method, request.RequestUri));
            ContentTypes.Add(request.Content?.Headers.ContentType?.MediaType);

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });
        }
    }
}
