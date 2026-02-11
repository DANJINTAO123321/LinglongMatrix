namespace LLMatrix.Contracts.Models
{
    /// <summary>
    /// Represents an MEP (Mechanical, Electrical, Plumbing) point.
    /// LL_MEP_Point
    /// </summary>
    public class MEPPoint
    {
        /// <summary>
        /// Unique identifier.
        /// LL_MEP_PointID
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Type of the point (e.g., "Socket", "Switch", "WaterPoint").
        /// Type
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// ID of the parent component (e.g., furniture) this point is bound to.
        /// Parent_ID
        /// </summary>
        public string ParentId { get; set; } = string.Empty;

        /// <summary>
        /// Offset from the parent component's position.
        /// Offset
        /// </summary>
        public Point3D Offset { get; set; }
    }
}
