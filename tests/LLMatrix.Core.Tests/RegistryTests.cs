using System.Linq;
using LLMatrix.Contracts.Models;
using Xunit;

namespace LLMatrix.Core.Tests
{
    public class RegistryTests
    {
        [Fact]
        public void RegisterRoom_ShouldStoreRoom()
        {
            // Arrange
            var registry = new Registry();
            var room = new Room
            {
                Id = "room-1",
                Tag = "Master Bedroom",
                FinishesThickness = 15
            };

            // Act
            registry.RegisterRoom(room);
            var retrieved = registry.GetRoom("room-1");

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal("Master Bedroom", retrieved.Tag);
            Assert.Single(registry.GetAllRooms());
        }

        [Fact]
        public void RegisterComponent_ShouldStoreComponent()
        {
            // Arrange
            var registry = new Registry();
            var component = new Component
            {
                Id = "comp-1",
                Type = "Bed",
                HostRoomId = "room-1"
            };

            // Act
            registry.RegisterComponent(component);
            var retrieved = registry.GetComponent("comp-1");

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal("Bed", retrieved.Type);
            Assert.Single(registry.GetComponentsByRoom("room-1"));
        }

        [Fact]
        public void RegisterMEPPoint_ShouldStorePoint()
        {
            // Arrange
            var registry = new Registry();
            var point = new MEPPoint
            {
                Id = "mep-1",
                Type = "Socket",
                ParentId = "comp-1"
            };

            // Act
            registry.RegisterMEPPoint(point);
            var retrieved = registry.GetMEPPoint("mep-1");

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal("Socket", retrieved.Type);
            Assert.Single(registry.GetMEPPointsByParent("comp-1"));
        }
    }
}
