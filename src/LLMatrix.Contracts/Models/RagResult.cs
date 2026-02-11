using System.Collections.Generic;

namespace LLMatrix.Contracts.Models
{
    /// <summary>
    /// Result returned by the RAG service.
    /// </summary>
    public class RagResult
    {
        /// <summary>
        /// The generated design advice or answer.
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// List of source documents referenced.
        /// </summary>
        public List<string> SourceDocuments { get; set; } = new List<string>();
    }
}
