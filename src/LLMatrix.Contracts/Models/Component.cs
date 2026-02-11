namespace LLMatrix.Contracts.Models
{
    /// <summary>
    /// Represents a furniture or equipment object (LL_Component).
    /// </summary>
    public class Component
    {
        /// <summary>
        /// Unique identifier.
        /// LL_ComponentID
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Type of the component (e.g., "Bedside Table", "Sofa").
        /// Type
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Position in 3D space.
        /// Position
        /// </summary>
        public Point3D Position { get; set; }

        /// <summary>
        /// Orientation in degrees.
        /// Orientation
        /// </summary>
        public double Orientation { get; set; }

        /// <summary>
        /// ID of the room this component belongs to.
        /// Host_Room_ID
        /// </summary>
        public string HostRoomId { get; set; } = string.Empty;
    }
}
