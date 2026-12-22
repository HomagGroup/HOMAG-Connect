using System.Net;

using HomagConnect.Base.TestBase.Attributes;
using HomagConnect.OrderManager.Client;
using HomagConnect.OrderManager.Contracts.ExternalOrders;
using HomagConnect.OrderManager.Tests.ConfigurationDataManagement;

using Newtonsoft.Json.Linq;

namespace HomagConnect.OrderManager.Tests.ExternalOrders
{
    [TestClass]
    [UnitTest("OrderManager.ExternalOrders")]
    public sealed class OrderManagerClientExternalOrdersTests
    {
        [TestMethod]
        public async Task CheckExternalOrdersOrderability_ValidRequest_PostsOrderIdsAndReturnsResults()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK,
                "{\"results\":[{\"orderId\":\"order-1\",\"status\":\"Ok\"},{\"orderId\":\"order-2\",\"status\":\"Changed\"},{\"orderId\":\"order-3\",\"status\":\"NotFound\"}]}");
            var client = new OrderManagerClient(new HttpClient(handler) { BaseAddress = new Uri("https://connect.example.com") });

            // Act
            var response = await client.CheckExternalOrdersOrderability(new CheckOrderabilityRequest { OrderIds = ["order-1", "order-2", "order-3"] });

            // Assert
            Assert.IsNotNull(handler.Request);
            Assert.AreEqual(HttpMethod.Post, handler.Request.Method);
            Assert.AreEqual("https://connect.example.com/api/orderManager/orders/external/orderability/check", handler.Request.RequestUri!.AbsoluteUri);
            var orderIds = JObject.Parse(handler.Body!)["orderIds"]!.ToObject<string[]>()!;
            Assert.HasCount(3, orderIds);
            Assert.AreEqual("order-1", orderIds[0]);
            Assert.HasCount(3, response.Results);
            Assert.AreEqual("order-1", response.Results[0].OrderId);
            Assert.AreEqual(OrderabilityStatus.Ok, response.Results[0].Status);
            Assert.AreEqual(OrderabilityStatus.Changed, response.Results[1].Status);
            Assert.AreEqual(OrderabilityStatus.NotFound, response.Results[2].Status);
        }
    }
}
