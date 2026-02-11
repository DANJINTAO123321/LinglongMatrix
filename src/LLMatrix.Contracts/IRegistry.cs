using System.Collections.Generic;
using LLMatrix.Contracts.Models;

namespace LLMatrix.Contracts
{
    /// <summary>
    /// Central registry for managing design objects (Rooms, Components, MEP Points).
    /// LL_Matrix.Registry
    /// </summary>
    public interface IRegistry
    {
        // Rooms
        void RegisterRoom(Room room);
        Room? GetRoom(string id);
        IEnumerable<Room> GetAllRooms();

        // Components
        void RegisterComponent(Component component);
        Component? GetComponent(string id);
        IEnumerable<Component> GetAllComponents();
        IEnumerable<Component> GetComponentsByRoom(string roomId);

        // MEP Points
        void RegisterMEPPoint(MEPPoint point);
        MEPPoint? GetMEPPoint(string id);
        IEnumerable<MEPPoint> GetAllMEPPoints();
        IEnumerable<MEPPoint> GetMEPPointsByParent(string parentId);

        // General
        void Clear();
    }
}
