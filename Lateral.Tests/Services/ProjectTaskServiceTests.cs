using Lateral.Application.Dtos;
using Lateral.Application.Services;
using Lateral.Domain.Entities;
using Lateral.Domain.Enums;
using Lateral.Domain.Repositories;
using Lateral.Tests.Fixtures;
using Moq;

namespace Lateral.Tests.Services
{
    public class ProjectTaskServiceTests : IClassFixture<ProjectTaskFixture>
    {
        private readonly ProjectTaskFixture _fixture;
        private readonly Mock<ITaskRepository> _mockRepository;
        private readonly ProjectTaskService _service;

        public ProjectTaskServiceTests(ProjectTaskFixture fixture)
        {
            _fixture = fixture;
            _mockRepository = new Mock<ITaskRepository>();
            _service = new ProjectTaskService(_mockRepository.Object);
        }

        #region GetByIdAsync Tests

        [Fact]
        public async Task GetByIdAsync_WithValidId_ShouldReturnTask()
        {
            // Arrange
            var task = _fixture.CreateValidTask();
            _mockRepository.Setup(r => r.GetByIdAsync(task.TaskId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            // Act
            var result = await _service.GetByIdAsync(task.TaskId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(task.TaskId, result.TaskId);
            Assert.Equal(task.Title, result.Title);
            Assert.Equal(task.Description, result.Description);
            _mockRepository.Verify(r => r.GetByIdAsync(task.TaskId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
        {
            // Arrange
            var invalidId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(invalidId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((ProjectTask?)null);

            // Act
            var result = await _service.GetByIdAsync(invalidId);

            // Assert
            Assert.Null(result);
            _mockRepository.Verify(r => r.GetByIdAsync(invalidId, It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_WithTasks_ShouldReturnAllTasks()
        {
            // Arrange
            var tasks = _fixture.CreateMultipleTasks(3).ToList();
            _mockRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(tasks);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
            _mockRepository.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_WithNoTasks_ShouldReturnEmptyCollection()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ProjectTask>());

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region CreateTaskAsync Tests

        [Fact]
        public async Task CreateTaskAsync_WithValidData_ShouldCreateTask()
        {
            // Arrange
            var createDto = new CreateTaskDto
            {
                Title = "New Task",
                Description = "New Description",
                DueDate = DateTime.UtcNow.AddDays(7),
                TaskPriority = TaskPriority.High,
                CreatorUserId = _fixture.CreatorUserId,
                AssignedUser = _fixture.AssignedUserId
            };

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<ProjectTask>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.CreateTaskAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(createDto.Title, result.Title);
            Assert.Equal(createDto.Description, result.Description);
            Assert.Equal(Domain.Enums.TaskStatus.NotStarted, result.Status);
            Assert.Equal(TaskPriority.High, result.TaskPriority);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<ProjectTask>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateTaskAsync_WithEmptyTitle_ShouldCreateTaskWithEmptyTitle()
        {
            // Arrange
            var createDto = new CreateTaskDto
            {
                Title = string.Empty,
                Description = "Description",
                DueDate = DateTime.UtcNow.AddDays(7),
                TaskPriority = TaskPriority.Low,
                CreatorUserId = _fixture.CreatorUserId
            };

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<ProjectTask>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.CreateTaskAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result.Title);
        }

        #endregion

        #region UpdateTaskStatusAsync Tests

        [Fact]
        public async Task UpdateTaskStatusAsync_WithValidData_ShouldUpdateStatus()
        {
            // Arrange
            var task = _fixture.CreateValidTask();
            var updateDto = new UpdateTaskStatusDto
            {
                TaskId = task.TaskId,
                NewStatus = Domain.Enums.TaskStatus.InProgress
            };

            _mockRepository.Setup(r => r.GetByIdAsync(task.TaskId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<ProjectTask>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.UpdateTaskStatusAsync(updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(Domain.Enums.TaskStatus.InProgress, result.Status);
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<ProjectTask>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateTaskStatusAsync_ToCompleted_ShouldSetCompletedAt()
        {
            // Arrange
            var task = _fixture.CreateValidTask();
            var updateDto = new UpdateTaskStatusDto
            {
                TaskId = task.TaskId,
                NewStatus = Domain.Enums.TaskStatus.Completed
            };

            var beforeUpdate = DateTime.UtcNow;
            _mockRepository.Setup(r => r.GetByIdAsync(task.TaskId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<ProjectTask>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.UpdateTaskStatusAsync(updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(Domain.Enums.TaskStatus.Completed, result.Status);
            Assert.NotNull(result.CompletedAt);
            Assert.True(result.CompletedAt >= beforeUpdate);
        }

        [Fact]
        public async Task UpdateTaskStatusAsync_WithNonExistentTask_ShouldReturnNull()
        {
            // Arrange
            var updateDto = new UpdateTaskStatusDto
            {
                TaskId = Guid.NewGuid(),
                NewStatus = Domain.Enums.TaskStatus.InProgress
            };

            _mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ProjectTask?)null);

            // Act
            var result = await _service.UpdateTaskStatusAsync(updateDto);

            // Assert
            Assert.Null(result);
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<ProjectTask>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        #endregion
    }
}