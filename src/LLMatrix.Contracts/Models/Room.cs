using System.Collections.Generic;

namespace LLMatrix.Contracts.Models
{
    /// <summary>
    /// Represents a room (space object) in the design.
    /// Corresponds to core class model LL_Room.
    /// </summary>
    public class Room
    {
        /// <summary>
        /// Unique identifier for the room.
        /// LL_RoomID
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Semantic tag of the room (e.g., "Master Bedroom", "Lobby").
        /// Tag
        /// </summary>
        public string Tag { get; set; } = string.Empty;

        /// <summary>
        /// Boundary of the room defined by a list of points (polyline).
        /// Boundary
        /// </summary>
        public List<Point> Boundary { get; set; } = new List<Point>();

        /// <summary>
        /// Thickness of the finishes in millimeters.
        /// Finishes
        /// </summary>
        public double FinishesThickness { get; set; }
    }
}
