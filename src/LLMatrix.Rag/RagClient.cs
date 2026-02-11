using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using LLMatrix.Contracts;
using LLMatrix.Contracts.Models;

namespace LLMatrix.Rag
{
    /// <summary>
    /// Implementation of IRagClient.
    /// Supports mock mode for offline testing and real API connection.
    /// Includes retry mechanism and logging.
    /// </summary>
    public class RagClient : IRagClient
    {
        private readonly ILogger<RagClient> _logger;
        private readonly bool _useMock;
        private const int MaxRetries = 3;
        private const int RetryDelayMilliseconds = 1000;

        public RagClient(ILogger<RagClient> logger, bool useMock = true)
        {
            _logger = logger;
            _useMock = useMock;
        }

        public async Task<RagResult> QueryAsync(string prompt, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Starting RAG query for prompt: {Prompt}", prompt);

            int retryCount = 0;
            while (true)
            {
                try
                {
                    if (_useMock)
                    {
                        return await QueryMockAsync(prompt, cancellationToken);
                    }
                    else
                    {
                        return await QueryRealApiAsync(prompt, cancellationToken);
                    }
                }
                catch (Exception ex)
                {
                    retryCount++;
                    _logger.LogWarning(ex, "RAG query failed. Attempt {RetryCount}/{MaxRetries}", retryCount, MaxRetries);

                    if (retryCount >= MaxRetries)
                    {
                        _logger.LogError(ex, "RAG query failed after {MaxRetries} attempts.", MaxRetries);
                        throw; // Re-throw the last exception
                    }

                    await Task.Delay(RetryDelayMilliseconds * retryCount, cancellationToken);
                }
            }
        }

        private Task<RagResult> QueryMockAsync(string prompt, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Executing RAG query in MOCK mode.");

            // Simulate network delay
            return Task.Delay(500, cancellationToken).ContinueWith(_ =>
            {
                var result = new RagResult
                {
                    Content = $"[MOCK] Answer for: {prompt}\n\nBased on standard design specifications, the recommended dimension is 150mm. Please verify with local codes.",
                    SourceDocuments = new List<string>
                    {
                        "DesignSpec_v1.pdf",
                        "BuildingCode_2025.pdf"
                    }
                };
                return result;
            }, cancellationToken);
        }

        private Task<RagResult> QueryRealApiAsync(string prompt, CancellationToken cancellationToken)
        {
            // Placeholder for real API implementation
            // In the future, this will use HttpClient to call the RAG service
            throw new NotImplementedException("Real API connection is not yet implemented. Please enable Mock mode.");
        }
    }
}
