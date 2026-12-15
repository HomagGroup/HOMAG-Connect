using System.Net;

using HomagConnect.Base.Contracts.Exceptions;
using HomagConnect.Base.TestBase.Attributes;

namespace HomagConnect.OrderManager.Tests.ConfigurationDataManagement
{
    [TestClass]
    [UnitTest("OrderManager.ConfigurationDataManagement")]
    public sealed class ConfigurationDataManagementClientTests
    {
        [TestMethod]
        public async Task GetLibraries_SendsGet_ReturnsLibraries()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK, "[{\"name\":\"Library A\",\"description\":\"First\"},{\"name\":\"Library B\"}]");
            var client = handler.CreateClient();

            // Act
            var result = (await client.GetLibraries()).ToArray();

            // Assert
            Assert.IsNotNull(handler.Request);
            Assert.AreEqual(HttpMethod.Get, handler.Request.Method);
            Assert.AreEqual("https://connect.example.com/api/orderManager/configurationDataManagement/libraries", handler.Request.RequestUri!.AbsoluteUri);
            Assert.HasCount(2, result);
            Assert.AreEqual("Library A", result[0].Name);
            Assert.AreEqual("First", result[0].Description);
            Assert.AreEqual("Library B", result[1].Name);
            Assert.IsNull(result[1].Description);
        }

        [TestMethod]
        public async Task GetLibraries_NullResponse_ReturnsEmpty()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.OK, "null");
            var client = handler.CreateClient();

            // Act
            var result = await client.GetLibraries();

            // Assert
            Assert.IsEmpty(result);
        }

        [TestMethod]
        public async Task GetLibraries_ProblemDetails_Throws()
        {
            // Arrange
            var handler = new StubHandler(HttpStatusCode.InternalServerError, "{\"type\":\"ProblemDetailsException\",\"title\":\"Server error\",\"status\":500}", "application/problem+json");
            var client = handler.CreateClient();

            // Act
            var exception = await Assert.ThrowsExactlyAsync<ProblemDetailsException>(() => client.GetLibraries());

            // Assert
            Assert.AreEqual("Server error", exception.Title);
        }
    }
}
