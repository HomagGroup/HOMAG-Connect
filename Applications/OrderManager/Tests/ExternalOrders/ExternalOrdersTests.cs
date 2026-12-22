using HomagConnect.Base.TestBase.Attributes;
using HomagConnect.OrderManager.Contracts.ExternalOrders;
using HomagConnect.OrderManager.Samples.ExternalOrders.Actions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HomagConnect.OrderManager.Tests.ExternalOrders
{
    [TestClass]
    [TestCategory("OrderManager")]
    [TestCategory("OrderManager.ExternalOrders")]
    public sealed class ExternalOrdersTests : OrderManagerTestBase
    {
        [TestMethod]
        [TemporaryDisabledOnServer(2027, 03, 01, "DF-ConfigurationDataManagement")]
        public async Task ActivateExternalOrderSession_NewSessionId_Succeeds()
        {
            var orderManager = GetOrderManagerClient();
            var sessionId = Guid.NewGuid().ToString();

            await ExternalOrderSamples.ActivateExternalOrderSession(orderManager, sessionId);
        }

        [TestMethod]
        [TemporaryDisabledOnServer(2027, 03, 01, "DF-ConfigurationDataManagement")]
        public async Task ActivateExternalOrderSession_SameSessionIdTwice_Succeeds()
        {
            var orderManager = GetOrderManagerClient();
            var sessionId = Guid.NewGuid().ToString();

            await ExternalOrderSamples.ActivateExternalOrderSession(orderManager, sessionId);
            await ExternalOrderSamples.ActivateExternalOrderSession(orderManager, sessionId);
        }

        [TestMethod]
        [TemporaryDisabledOnServer(2027, 03, 01, "DF-ConfigurationDataManagement")]
        public async Task CheckExternalOrdersOrderability_UnknownAndInvalidOrderIds_ReturnsNotFound()
        {
            var orderManager = GetOrderManagerClient();
            var unknownOrderId = Guid.NewGuid().ToString();

            var response = await ExternalOrderSamples.CheckExternalOrdersOrderability(orderManager, unknownOrderId, "invalid");

            Assert.HasCount(2, response.Results);
            Assert.AreEqual(unknownOrderId, response.Results[0].OrderId);
            Assert.AreEqual(OrderabilityStatus.NotFound, response.Results[0].Status);
            Assert.AreEqual("invalid", response.Results[1].OrderId);
            Assert.AreEqual(OrderabilityStatus.NotFound, response.Results[1].Status);
        }
    }
}
