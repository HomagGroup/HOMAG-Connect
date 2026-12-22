using System.Net;
using System.Text;

using HomagConnect.Base.Contracts.Exceptions;
using HomagConnect.Base.TestBase.Attributes;
using HomagConnect.MaterialManager.Client;
using HomagConnect.MaterialManager.Contracts.Request;
using HomagConnect.MaterialManager.Contracts.Update;

using Newtonsoft.Json;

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
    public async Task UpdateTypes_SendTheUpdateAsOneNamedFormFieldWithoutFile()
    {
        using var handler = new RequestCaptureHandler((_, _) => "{}");
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);

        await boards.UpdateBoardType("BOARD-001", new MaterialManagerUpdateBoardType { Density = 650 });
        await boards.UpdateBoardType("BOARD-001", new MaterialManagerUpdateBoardType { Density = 650 }, []);
        await edgebands.UpdateEdgebandType("EDGE-001", new MaterialManagerUpdateEdgebandType { DefaultLength = 150 });
        await edgebands.UpdateEdgebandType("EDGE-001", new MaterialManagerUpdateEdgebandType { DefaultLength = 150 }, []);

        // The gateway reads the first form field without a file and deserializes it with Newtonsoft.Json defaults.
        handler.Parts.ShouldAllBe(parts => parts.Count == 1 && parts[0].FileName == null);
        handler.Parts.Select(parts => parts[0].Name).ShouldBe(["boardTypeUpdate", "boardTypeUpdate", "edgebandTypeUpdate", "edgebandTypeUpdate"]);
        handler.Parts.Take(2).ShouldAllBe(parts => JsonConvert.DeserializeObject<MaterialManagerUpdateBoardType>(parts[0].Body)!.Density == 650);
        handler.Parts.Skip(2).ShouldAllBe(parts => JsonConvert.DeserializeObject<MaterialManagerUpdateEdgebandType>(parts[0].Body)!.DefaultLength == 150);
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task UpdateTypes_WithBlankCode_ThrowArgumentExceptionWithoutRequest()
    {
        using var handler = new RequestCaptureHandler((_, _) => "{}");
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);

        await Should.ThrowAsync<ArgumentException>(() => boards.UpdateBoardType(" ", new MaterialManagerUpdateBoardType()));
        await Should.ThrowAsync<ArgumentException>(() => boards.UpdateBoardType(" ", new MaterialManagerUpdateBoardType(), []));
        await Should.ThrowAsync<ArgumentException>(() => edgebands.UpdateEdgebandType(" ", new MaterialManagerUpdateEdgebandType()));
        await Should.ThrowAsync<ArgumentException>(() => edgebands.UpdateEdgebandType(" ", new MaterialManagerUpdateEdgebandType(), []));

        handler.Requests.ShouldBeEmpty();
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task UpdateTypes_WithNullResponse_ThrowProblemDetailsException()
    {
        using var handler = new RequestCaptureHandler((_, _) => "null");
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);

        await Should.ThrowAsync<ProblemDetailsException>(() => boards.UpdateBoardType("BOARD-001", new MaterialManagerUpdateBoardType()));
        await Should.ThrowAsync<ProblemDetailsException>(() => edgebands.UpdateEdgebandType("EDGE-001", new MaterialManagerUpdateEdgebandType()));
        await Should.ThrowAsync<ProblemDetailsException>(() => edgebands.UpdateEdgebandType("EDGE-001", new MaterialManagerUpdateEdgebandType(), []));
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task CreateTypes_WhenGatewayReportsDuplicateCode_KeepTheValidationTextInDetailAndMessage()
    {
        // Body as the API gateway forwards the intelliSettings validation problem (type, title, detail and status only).
        const string body = """
            {"type":"BadRequest","title":"Validation failed, cannot create boardType.","status":400,
             "detail":"[{\"property\":\"BoardCode\",\"error\":\"Given value is not unique.\"}]"}
            """;
        using var handler = new RequestCaptureHandler((_, _) => body, HttpStatusCode.BadRequest, "application/problem+json");
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);
        Func<Task>[] creates =
        [
            () => boards.CreateBoardType(Board()),
            () => boards.CreateBoardType(Board(), []),
            () => edgebands.CreateEdgebandType(Edgeband()),
            () => edgebands.CreateEdgebandType(Edgeband(), [])
        ];

        foreach (var create in creates)
        {
            var exception = await Should.ThrowAsync<HttpRequestException>(create);

            exception.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            exception.Message.ShouldContain(CodeNotUniqueText);
            var problem = exception.InnerException.ShouldBeOfType<ProblemDetailsException>();
            problem.Type.ShouldBe("BadRequest");
            problem.Status.ShouldBe(400);
            problem.Detail.ShouldContain(CodeNotUniqueText);
            problem.Title.ShouldNotContain(CodeNotUniqueText);
        }
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    public async Task DeleteTypes_WhenGatewayReportsIncompleteDeletion_KeepTheProblemType()
    {
        const string body = """
            {"type":"MaterialDeletionIncompleteException","title":"Deletion incomplete.","status":400,
             "detail":"The board type BOARD-001 could not be deleted because 1 board entity is left."}
            """;
        using var handler = new RequestCaptureHandler((_, _) => body, HttpStatusCode.BadRequest, "application/problem+json");
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);

        foreach (var delete in DeleteCalls(boards, edgebands))
        {
            var exception = await Should.ThrowAsync<HttpRequestException>(delete);

            exception.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            var problem = exception.InnerException.ShouldBeOfType<ProblemDetailsException>();
            problem.Type.ShouldBe("MaterialDeletionIncompleteException");
            problem.Status.ShouldBe(400);
        }
    }

    [TestMethod]
    [UnitTest("MaterialManager.Material")]
    [DataRow("""{"type":"NotFound","title":"Not found.","status":404,"detail":"Board type BOARD-001 not found."}""", "application/problem+json")]
    [DataRow("", "application/json")]
    public async Task DeleteTypes_WhenGatewayAnswersNotFound_ExposeStatus404(string body, string mediaType)
    {
        using var handler = new RequestCaptureHandler((_, _) => body, HttpStatusCode.NotFound, mediaType);
        using var httpClient = CreateHttpClient(handler);
        var boards = new MaterialManagerClientMaterialBoards(httpClient);
        var edgebands = new MaterialManagerClientMaterialEdgebands(httpClient);

        foreach (var delete in DeleteCalls(boards, edgebands))
        {
            var exception = await Should.ThrowAsync<HttpRequestException>(delete);

            exception.StatusCode.ShouldBe(HttpStatusCode.NotFound);
            if (body.Length > 0)
            {
                exception.InnerException.ShouldBeOfType<ProblemDetailsException>().Status.ShouldBe(404);
            }
        }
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

    private const string CodeNotUniqueText = "Given value is not unique.";

    private static HttpClient CreateHttpClient(HttpMessageHandler handler)
    {
        return new HttpClient(handler) { BaseAddress = new Uri("https://connect.example.com/") };
    }

    private static MaterialManagerRequestBoardType Board() => new()
    {
        BoardCode = "BOARD-001",
        MaterialCode = "MAT-001",
        Length = 2800,
        Width = 2070,
        Thickness = 19
    };

    private static MaterialManagerRequestEdgebandType Edgeband() => new()
    {
        EdgebandCode = "EDGE-001",
        Height = 23,
        Thickness = 0.8
    };

    private static Func<Task>[] DeleteCalls(MaterialManagerClientMaterialBoards boards, MaterialManagerClientMaterialEdgebands edgebands) =>
    [
        () => boards.DeleteBoardTypes(["BOARD-001"]),
        () => boards.DeleteBoardType("BOARD-001"),
        () => edgebands.DeleteEdgebandTypes(["EDGE-001"]),
        () => edgebands.DeleteEdgebandType("EDGE-001")
    ];

    private sealed record CapturedPart(string? Name, string? FileName, string Body);

    private sealed class RequestCaptureHandler(
        Func<HttpRequestMessage, int, string> respond,
        HttpStatusCode statusCode = HttpStatusCode.OK,
        string mediaType = "application/json") : HttpMessageHandler
    {
        public List<(HttpMethod Method, Uri? RequestUri)> Requests { get; } = [];

        public List<string?> ContentTypes { get; } = [];

        public List<List<CapturedPart>> Parts { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = respond(request, Requests.Count);
            Requests.Add((request.Method, request.RequestUri));
            ContentTypes.Add(request.Content?.Headers.ContentType?.MediaType);

            var parts = new List<CapturedPart>();
            if (request.Content is MultipartFormDataContent multipart)
            {
                foreach (var part in multipart)
                {
                    var disposition = part.Headers.ContentDisposition;
                    parts.Add(new CapturedPart(disposition?.Name?.Trim('"'), disposition?.FileName?.Trim('"'),
                        await part.ReadAsStringAsync(cancellationToken)));
                }

                Parts.Add(parts);
            }

            return new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(body, Encoding.UTF8, mediaType)
            };
        }
    }
}
