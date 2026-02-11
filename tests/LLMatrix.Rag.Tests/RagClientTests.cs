using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using LLMatrix.Rag;
using LLMatrix.Contracts.Models;

namespace LLMatrix.Rag.Tests
{
    public class RagClientTests
    {
        [Fact]
        public async Task QueryAsync_WithMockEnabled_ReturnsMockData()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<RagClient>>();
            var client = new RagClient(mockLogger.Object, useMock: true);

            // Act
            var result = await client.QueryAsync("test prompt");

            // Assert
            Assert.NotNull(result);
            Assert.Contains("[MOCK]", result.Content);
            Assert.Contains("test prompt", result.Content);
            Assert.NotEmpty(result.SourceDocuments);
        }

        [Fact]
        public async Task QueryAsync_WithMockDisabled_ThrowsNotImplementedException_AfterRetries()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<RagClient>>();
            var client = new RagClient(mockLogger.Object, useMock: false);

            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(async () =>
            {
                await client.QueryAsync("test prompt");
            });

            // Verify logging happened (indicating retries)
            // It should log Warning 3 times and Error 1 time
            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.AtLeast(3));

            mockLogger.Verify(
               x => x.Log(
                   LogLevel.Error,
                   It.IsAny<EventId>(),
                   It.Is<It.IsAnyType>((v, t) => true),
                   It.IsAny<Exception>(),
                   It.IsAny<Func<It.IsAnyType, Exception, string>>()),
               Times.Once);
        }
    }
}
