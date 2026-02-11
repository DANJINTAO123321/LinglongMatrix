using System.Threading;
using System.Threading.Tasks;
using LLMatrix.Contracts.Models;

namespace LLMatrix.Contracts
{
    /// <summary>
    /// Interface for Retrieval-Augmented Generation (RAG) client.
    /// Provides access to the knowledge base for design specifications and advice.
    /// </summary>
    public interface IRagClient
    {
        /// <summary>
        /// Queries the RAG system with a prompt.
        /// Corresponds to LL_Matrix.API.Query_RAG(prompt).
        /// </summary>
        /// <param name="prompt">The natural language query (e.g., "What is the standard finish thickness for a master bedroom?").</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A RagResult containing the advice and sources.</returns>
        Task<RagResult> QueryAsync(string prompt, CancellationToken cancellationToken = default);
    }
}
