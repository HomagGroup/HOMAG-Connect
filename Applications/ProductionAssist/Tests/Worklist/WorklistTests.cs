using System.Net;
using System.Text;

using HomagConnect.Base.Contracts;
using HomagConnect.Base.Contracts.Enumerations;
using HomagConnect.Base.TestBase.Attributes;
using HomagConnect.ProductionAssist.Client;
using HomagConnect.ProductionAssist.Contracts.Cutting.Enumerations;
using HomagConnect.ProductionAssist.Contracts.Worklist;
using HomagConnect.ProductionManager.Contracts.Orders;
using HomagConnect.ProductionManager.Contracts.ProductionItems;
using HomagConnect.ProductionManager.Contracts.Rework;

using Newtonsoft.Json;

using Shouldly;

namespace HomagConnect.ProductionAssist.Tests.Worklist;

[TestClass]
public class WorklistTests
{
    [TestMethod]
    [UnitTest("ProductionAssist")]
    public void Worklist_RoundTrip_KeepsEntryAndItemTypes()
    {
        var jobId = Guid.NewGuid();
        WorklistEntry[] entries =
        [
            new FeedbackWorklistEntry
            {
                Item = new Part { Id = "P1" }, Order = new Order { OrderNumber = "10001234", OrderName = "Kitchen", Company = "Muster GmbH" }, RemainingQuantity = 1,
                ProducedQuantity = 1, QuantityOfReworks = 2, AllChildrenCompleted = true,
                Preconditions = new ProductionPreconditions { RequiresEdgebanding = true, StatusEdgebanding = ProductionStepState.InProduction }
            },
            new SortingWorklistEntry
            {
                Item = new AssemblyGroup { Id = "A1" }, SortingMode = SortingMode.Remove, Quantity = 1, QuantityTotal = 2, SortingState = SortingState.Placed,
                StorageLocations = [new StorageLocation { LocationId = "S1", Name = "Shelf 1" }], EdgeKey = "ABS"
            },
            new ReworkWorklistEntry
            {
                Item = new Part { Id = "P2" }, ReworkId = "RW1", QuantityOfReworks = 1, State = ReworkState.Transferred, Category = ReworkCategory.CNC,
                Reason = ReworkReason.PartDamaged, LastWorkstationGroup = WorkstationGroup.Edgebanding
            },
            new CuttingWorklistEntry
            {
                Type = WorklistEntryType.Nesting, Item = new Part { Id = "P3" }, JobId = jobId, PatternId = Guid.NewGuid(), PatternIndex = 1,
                CuttingState = CuttingState.Started, PartSequence = "1.3", CuttingQuantity = 1, CuttingQuantityTotal = 2
            }
        ];

        var json = JsonConvert.SerializeObject(entries, SerializerSettings.Default);
        var result = JsonConvert.DeserializeObject<WorklistEntry[]>(json, SerializerSettings.Default)!;

        json.ShouldContain("\"Nesting\"");
        var feedback = result[0].ShouldBeOfType<FeedbackWorklistEntry>();
        feedback.Item.ShouldBeOfType<Part>().Id.ShouldBe("P1");
        feedback.Order!.OrderName.ShouldBe("Kitchen");
        feedback.Order.Company.ShouldBe("Muster GmbH");
        feedback.QuantityOfReworks.ShouldBe(2);
        feedback.AllChildrenCompleted.ShouldBeTrue();
        feedback.Preconditions!.StatusEdgebanding.ShouldBe(ProductionStepState.InProduction);
        var sorting = result[1].ShouldBeOfType<SortingWorklistEntry>();
        sorting.Item.ShouldBeOfType<AssemblyGroup>();
        sorting.SortingState.ShouldBe(SortingState.Placed);
        sorting.StorageLocations!.Single().Name.ShouldBe("Shelf 1");
        var rework = result[2].ShouldBeOfType<ReworkWorklistEntry>();
        rework.State.ShouldBe(ReworkState.Transferred);
        rework.LastWorkstationGroup.ShouldBe(WorkstationGroup.Edgebanding);
        var cutting = result[3].ShouldBeOfType<CuttingWorklistEntry>();
        cutting.Type.ShouldBe(WorklistEntryType.Nesting);
        cutting.JobId.ShouldBe(jobId);
        cutting.CuttingState.ShouldBe(CuttingState.Started);
    }

    [TestMethod]
    [UnitTest("ProductionAssist")]
    public void Worklist_UnknownType_DeserializesCommonProperties()
    {
        const string json = "[{\"type\":\"Packaging\",\"item\":{\"type\":\"Part\",\"id\":\"P1\"},\"order\":{\"orderNumber\":\"10001234\"}}]";

        var entry = JsonConvert.DeserializeObject<WorklistEntry[]>(json, SerializerSettings.Default)!.Single();

        entry.GetType().ShouldBe(typeof(WorklistEntry));
        entry.Type.ShouldBe(WorklistEntryType.Unknown);
        entry.Item.ShouldBeOfType<Part>();
        entry.Order!.OrderNumber.ShouldBe("10001234");
    }

    [TestMethod]
    [UnitTest("ProductionAssist")]
    public async Task GetWorklist_RequestsWorkstationRouteWithPagingAndSortingMode()
    {
        var workstationId = Guid.NewGuid();
        using var handler = new WorklistHandler("[{\"type\":\"Sorting\",\"item\":{\"type\":\"Part\",\"id\":\"P1\"},\"sortingMode\":\"Remove\",\"quantity\":1}]");
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://connect.example.com/") };
        var client = new ProductionAssistClient(httpClient);

        var worklist = (await client.GetWorklist(workstationId, SortingMode.Remove, 50, 100))!.ToArray();

        handler.Requests.Single().PathAndQuery.ShouldBe($"/api/productionAssist/workstations/{workstationId}/worklist?take=50&skip=100&sortingMode=Remove");
        worklist.Single().ShouldBeOfType<SortingWorklistEntry>().SortingMode.ShouldBe(SortingMode.Remove);
    }

    [TestMethod]
    [UnitTest("ProductionAssist")]
    public async Task GetWorklist_InvalidPaging_Throws()
    {
        using var httpClient = new HttpClient { BaseAddress = new Uri("https://connect.example.com/") };
        var client = new ProductionAssistClient(httpClient);

        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.GetWorklist(Guid.NewGuid(), take: 0));
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.GetWorklist(Guid.NewGuid(), skip: -1));
    }

    private sealed class WorklistHandler(string response) : HttpMessageHandler
    {
        public List<Uri> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request.RequestUri!);

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(response, Encoding.UTF8, "application/json")
            });
        }
    }
}
