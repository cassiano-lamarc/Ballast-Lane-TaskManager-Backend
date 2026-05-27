using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TaskManager.Application.Services;
using TaskManager.Domain.DTO.Requests;
using TaskManager.Domain.Interfaces;
using DomainTask = TaskManager.Domain.Entities.Task;
using Xunit;

namespace TaskManager.UnitTests.Services
{
    public class TaskServiceTests
    {
        [Fact]
        public async Task CreateAsync_ReturnsCreatedId()
        {
            // Arrange
            var request = new TaskRequest { UserId = Guid.NewGuid(), Title = "t1", Description = "d", DueDate = DateTime.UtcNow };
            var created = DomainTask.Create(request);

            var repoMock = new Mock<ITaskRepository>();
            repoMock.Setup(r => r.CreateAsync(It.IsAny<DomainTask>())).ReturnsAsync(created);

            var service = new TaskService(repoMock.Object);

            // Act
            var id = await service.CreateAsync(request);

            // Assert
            id.Should().Be(created.Id);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsTask_WhenExists()
        {
            var existing = new DomainTask { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Title = "t", Description = "d", DueDate = DateTime.UtcNow };
            var repoMock = new Mock<ITaskRepository>();
            repoMock.Setup(r => r.GetByIdAsync(existing.Id)).ReturnsAsync(existing);

            var service = new TaskService(repoMock.Object);
            var result = await service.GetByIdAsync(existing.Id);

            result.Should().NotBeNull();
            result!.Id.Should().Be(existing.Id);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
        {
            var id = Guid.NewGuid();
            var repoMock = new Mock<ITaskRepository>();
            repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((DomainTask?)null);

            var service = new TaskService(repoMock.Object);
            var result = await service.GetByIdAsync(id);

            result.Should().BeNull();
        }

        [Fact]
        public async Task GetByUserIdAsync_ReturnsList()
        {
            var userId = Guid.NewGuid();
            var list = new List<DomainTask>
            {
                new DomainTask { Id = Guid.NewGuid(), UserId = userId, Title = "t1", DueDate = DateTime.UtcNow },
                new DomainTask { Id = Guid.NewGuid(), UserId = userId, Title = "t2", DueDate = DateTime.UtcNow }
            };

            var repoMock = new Mock<ITaskRepository>();
            repoMock.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(list);

            var service = new TaskService(repoMock.Object);
            var result = await service.GetByUserIdAsync(userId);

            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsTrue_WhenTaskExistsAndRepositoryUpdates()
        {
            var existing = new DomainTask { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Title = "t", DueDate = DateTime.UtcNow };
            var request = new TaskRequest { Id = existing.Id, UserId = existing.UserId, Title = "updated", DueDate = existing.DueDate };

            var repoMock = new Mock<ITaskRepository>();
            repoMock.Setup(r => r.GetByIdAsync(existing.Id)).ReturnsAsync(existing);
            repoMock.Setup(r => r.UpdateAsync(It.IsAny<DomainTask>())).ReturnsAsync(true);

            var service = new TaskService(repoMock.Object);

            var result = await service.UpdateAsync(request);

            // Desired behavior: true when update succeeds
            result.Should().BeTrue();
            repoMock.Verify(r => r.UpdateAsync(It.IsAny<DomainTask>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsFalse_WhenTaskNotFound()
        {
            var request = new TaskRequest { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Title = "x", DueDate = DateTime.UtcNow };

            var repoMock = new Mock<ITaskRepository>();
            repoMock.Setup(r => r.GetByIdAsync(request.Id)).ReturnsAsync((DomainTask?)null);

            var service = new TaskService(repoMock.Object);

            var result = await service.UpdateAsync(request);

            // Desired behavior: false when task not found
            result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteAsync_ReturnsTrue_WhenRepositoryDeletes()
        {
            var id = Guid.NewGuid();
            var repoMock = new Mock<ITaskRepository>();
            repoMock.Setup(r => r.DeleteAsync(id)).ReturnsAsync(true);

            var service = new TaskService(repoMock.Object);
            var result = await service.DeleteAsync(id);

            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalse_WhenRepositoryDoesNotDelete()
        {
            var id = Guid.NewGuid();
            var repoMock = new Mock<ITaskRepository>();
            repoMock.Setup(r => r.DeleteAsync(id)).ReturnsAsync(false);

            var service = new TaskService(repoMock.Object);
            var result = await service.DeleteAsync(id);

            result.Should().BeFalse();
        }
    }
}

