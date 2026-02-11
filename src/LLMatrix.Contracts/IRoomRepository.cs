using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LLMatrix.Contracts.Models;

namespace LLMatrix.Contracts
{
    /// <summary>
    /// Interface for managing Room (Space) objects.
    /// Handles storage, retrieval, and spatial queries for rooms.
    /// </summary>
    public interface IRoomRepository
    {
        /// <summary>
        /// Retrieves a room that contains the specified point.
        /// Corresponds to LL_Matrix.API.Get_Room_By_Point(pt).
        /// </summary>
        /// <param name="point">The coordinate to check.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The Room object containing the point, or null if no room is found.</returns>
        Task<Room?> GetRoomByPointAsync(Point point, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a room by its unique ID.
        /// </summary>
        /// <param name="id">The unique identifier of the room.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The Room object, or null if not found.</returns>
        Task<Room?> GetRoomByIdAsync(string id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds a new room to the repository.
        /// </summary>
        /// <param name="room">The room to add.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task AddRoomAsync(Room room, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an existing room in the repository.
        /// </summary>
        /// <param name="room">The room with updated information.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task UpdateRoomAsync(Room room, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all rooms in the current context.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A collection of all rooms.</returns>
        Task<IEnumerable<Room>> GetAllRoomsAsync(CancellationToken cancellationToken = default);
    }
}
