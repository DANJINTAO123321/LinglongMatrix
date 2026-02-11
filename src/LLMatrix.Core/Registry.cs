using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using LLMatrix.Contracts;
using LLMatrix.Contracts.Models;

namespace LLMatrix.Core
{
    /// <summary>
    /// Implementation of the central registry.
    /// Stores objects in thread-safe collections.
    /// </summary>
    public class Registry : IRegistry
    {
        private readonly ConcurrentDictionary<string, Room> _rooms = new();
        private readonly ConcurrentDictionary<string, Component> _components = new();
        private readonly ConcurrentDictionary<string, MEPPoint> _mepPoints = new();

        // Rooms
        public void RegisterRoom(Room room)
        {
            if (string.IsNullOrEmpty(room.Id)) return;
            _rooms[room.Id] = room;
        }

        public Room? GetRoom(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            _rooms.TryGetValue(id, out var room);
            return room;
        }

        public IEnumerable<Room> GetAllRooms()
        {
            return _rooms.Values;
        }

        // Components
        public void RegisterComponent(Component component)
        {
            if (string.IsNullOrEmpty(component.Id)) return;
            _components[component.Id] = component;
        }

        public Component? GetComponent(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            _components.TryGetValue(id, out var component);
            return component;
        }

        public IEnumerable<Component> GetAllComponents()
        {
            return _components.Values;
        }

        public IEnumerable<Component> GetComponentsByRoom(string roomId)
        {
            return _components.Values.Where(c => c.HostRoomId == roomId);
        }

        // MEP Points
        public void RegisterMEPPoint(MEPPoint point)
        {
            if (string.IsNullOrEmpty(point.Id)) return;
            _mepPoints[point.Id] = point;
        }

        public MEPPoint? GetMEPPoint(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            _mepPoints.TryGetValue(id, out var point);
            return point;
        }

        public IEnumerable<MEPPoint> GetAllMEPPoints()
        {
            return _mepPoints.Values;
        }

        public IEnumerable<MEPPoint> GetMEPPointsByParent(string parentId)
        {
            return _mepPoints.Values.Where(p => p.ParentId == parentId);
        }

        public void Clear()
        {
            _rooms.Clear();
            _components.Clear();
            _mepPoints.Clear();
        }
    }
}
