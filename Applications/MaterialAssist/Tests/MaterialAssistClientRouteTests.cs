using System.Net;
using System.Text;

using HomagConnect.MaterialAssist.Client;
using HomagConnect.MaterialAssist.Contracts.Update;
using HomagConnect.MaterialManager.Contracts.Request;

using Shouldly;

namespace HomagConnect.MaterialAssist.Tests;

[TestClass]
public class MaterialAssistClientRouteTests
{
    [TestMethod]
    public async Task CreateMaterialTypes_UsesMaterialManagerResourceRoutes()
    {
        using var handler = new RequestCaptureHandler();
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://connect.example.com/") };
        var boards = new MaterialAssistClientBoards(httpClient);
        var edgebands = new MaterialAssistClientEdgebands(httpClient);

        await boards.CreateBoardType(new MaterialManagerRequestBoardType
        {
            BoardCode = "BOARD-001",
            MaterialCode = "MAT-001",
            Length = 2800,
            Width = 2070,
            Thickness = 19
        });
        await edgebands.CreateEdgebandType(new MaterialManagerRequestEdgebandType
        {
            EdgebandCode = "EDGE-001",
            Height = 23,
            Thickness = 0.8
        });

        handler.Requests.Count.ShouldBe(2);
        handler.Requests[0].Method.ShouldBe(HttpMethod.Post);
        handler.Requests[0].RequestUri!.AbsolutePath.ShouldBe("/api/materialManager/materials/boards");
        handler.Requests[1].Method.ShouldBe(HttpMethod.Post);
        handler.Requests[1].RequestUri!.AbsolutePath.ShouldBe("/api/materialManager/materials/edgebands");
    }

    [TestMethod]
    public async Task DeleteEntities_WithManyIds_SendsSeveralRequestsWithEachIdOnce()
    {
        using var handler = new RequestCaptureHandler();
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://connect.example.com/") };
        var boards = new MaterialAssistClientBoards(httpClient);
        var edgebands = new MaterialAssistClientEdgebands(httpClient);
        var ids = Enumerable.Range(0, 200).Select(i => $"ENTITY-{i:000}").ToList();

        await boards.DeleteBoardEntities([..ids, ids[0], " "]);
        var boardRequests = handler.Requests.ToList();
        handler.Requests.Clear();
        await edgebands.DeleteEdgebandEntity([..ids, ids[0], " "]);
        var edgebandRequests = handler.Requests.ToList();

        boardRequests.Count.ShouldBeGreaterThan(1);
        boardRequests.ShouldAllBe(r => r.Method == HttpMethod.Delete && r.RequestUri!.AbsolutePath == "/api/materialAssist/boardEntities");
        SentIds(boardRequests).ShouldBe(ids);
        edgebandRequests.Count.ShouldBeGreaterThan(1);
        edgebandRequests.ShouldAllBe(r => r.Method == HttpMethod.Delete && r.RequestUri!.AbsolutePath == "/api/materialAssist/edgebandEntities");
        SentIds(edgebandRequests).ShouldBe(ids);
    }

    [TestMethod]
    public async Task DeleteEntities_WithNoIds_SendsNoRequest()
    {
        using var handler = new RequestCaptureHandler();
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://connect.example.com/") };
        var boards = new MaterialAssistClientBoards(httpClient);
        var edgebands = new MaterialAssistClientEdgebands(httpClient);

        await boards.DeleteBoardEntities([]);
        await edgebands.DeleteEdgebandEntity([]);

        handler.Requests.ShouldBeEmpty();
        await Should.ThrowAsync<ArgumentNullException>(() => boards.DeleteBoardEntities(null!));
        await Should.ThrowAsync<ArgumentNullException>(() => edgebands.DeleteEdgebandEntity((IEnumerable<string>)null!));
    }

    [TestMethod]
    public async Task UpdateAndDeleteSingleEntities_UseKeyedRoutes()
    {
        using var handler = new RequestCaptureHandler();
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://connect.example.com/") };
        var boards = new MaterialAssistClientBoards(httpClient);
        var edgebands = new MaterialAssistClientEdgebands(httpClient);

        await boards.UpdateBoardEntity("BE 001", new MaterialAssistUpdateBoardEntity());
        await boards.DeleteBoardEntity("BE 001");
        await edgebands.UpdateEdgebandEntity("EE/001", new MaterialAssistUpdateEdgebandEntity());
        await edgebands.DeleteEdgebandEntity("EE/001");

        handler.Requests.Select(r => (r.Method, r.RequestUri!.PathAndQuery)).ShouldBe(
        [
            (HttpMethod.Patch, "/api/materialAssist/boardEntities/BE%20001"),
            (HttpMethod.Delete, "/api/materialAssist/boardEntities/BE%20001"),
            (HttpMethod.Patch, "/api/materialAssist/edgebandEntities/EE%2F001"),
            (HttpMethod.Delete, "/api/materialAssist/edgebandEntities/EE%2F001")
        ]);
        await Should.ThrowAsync<ArgumentException>(() => boards.UpdateBoardEntity(" ", new MaterialAssistUpdateBoardEntity()));
        await Should.ThrowAsync<ArgumentException>(() => boards.DeleteBoardEntity(" "));
        await Should.ThrowAsync<ArgumentException>(() => edgebands.UpdateEdgebandEntity(" ", new MaterialAssistUpdateEdgebandEntity()));
        handler.Requests.Count.ShouldBe(4);
    }

    [TestMethod]
    public async Task GetEntitiesWithoutTake_DoNotSendPagingParameters()
    {
        using var handler = new RequestCaptureHandler("[]");
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://connect.example.com/") };
        var boards = new MaterialAssistClientBoards(httpClient);
        var edgebands = new MaterialAssistClientEdgebands(httpClient);

        await boards.GetBoardEntities();
        await edgebands.GetEdgebandEntities(DateTimeOffset.UnixEpoch);

        handler.Requests.Select(r => r.RequestUri!.PathAndQuery).ShouldBe(
        [
            "/api/materialAssist/boardEntities",
            "/api/materialAssist/edgebandEntities?changedSince=1970-01-01T00%3A00%3A00.0000000%2B00%3A00"
        ]);
    }

    private static List<string> SentIds(IEnumerable<(HttpMethod Method, Uri? RequestUri)> requests)
    {
        return requests
            .SelectMany(r => r.RequestUri!.Query.TrimStart('?').Split('&'))
            .Select(parameter => Uri.UnescapeDataString(parameter.Substring("Id=".Length)))
            .ToList();
    }

    private sealed class RequestCaptureHandler(string responseBody = "{}") : HttpMessageHandler
    {
        public List<(HttpMethod Method, Uri? RequestUri)> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add((request.Method, request.RequestUri));
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
            });
        }
    }
}
