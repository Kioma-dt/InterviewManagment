using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Tests.Controllers
{
    using FluentAssertions;
    using InterviewManagment.API.Clients.Repositories.Abstractions;
    using InterviewManagment.API.Controllers;
    using InterviewManagment.Models.Entities;
    using InterviewManagment.Models.Exceptions;
    using InterviewManagment.Models.InterviewTaskFilters;
    using InterviewManagment.Models.Requstes;
    using Moq;
    using Xunit;

    public class InterviewTasksControllerTests
    {
        private readonly Mock<IInterviewTasksRepository> _repoMock;

        private readonly InterviewTasksController _controller;

        public InterviewTasksControllerTests()
        {
            _repoMock = new Mock<IInterviewTasksRepository>();

            _controller = new InterviewTasksController(
                _repoMock.Object);
        }

        [Fact]
        public async Task GetById_ShouldReturnResponse()
        {
            var task = new InterviewTask(
                "Binary Search",
                3,
                "Algorithms");

            _repoMock.Setup(x =>
                x.GetById(task.Id))
                .ReturnsAsync(task);

            var result = await _controller.GetById(task.Id);

            result.Content.Should().Be(task.Content);
            result.Level.Should().Be(task.DifficultyLevel);
            result.Theme.Should().Be(task.Theme);
        }

        [Fact]
        public async Task GetById_NoEntity_ShouldThrow()
        {
            _repoMock.Setup(x =>
                x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((InterviewTask?)null);

            Func<Task> act = async () =>
                await _controller.GetById(Guid.NewGuid());

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }

        [Fact]
        public async Task Create_ShouldCreateInterviewTask()
        {
            var request = new CreateInterviewTaskRequest(
                "Binary Search",
                5,
                "Algorithms");

            var result = await _controller.Create(request);

            result.Content.Should().Be(request.Content);
            result.Level.Should().Be(request.DifficultyLevel);
            result.Theme.Should().Be(request.Theme);

            _repoMock.Verify(
                x => x.Add(It.IsAny<InterviewTask>()),
                Times.Once);
        }

        [Fact]
        public async Task Create_InvalidDifficulty_ShouldThrow()
        {
            var request = new CreateInterviewTaskRequest(
                "Task",
                100,
                "Theme");

            Func<Task> act = async () =>
                await _controller.Create(request);

            await act.Should()
                .ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task Update_ShouldUpdateTask()
        {
            var task = new InterviewTask(
                "Old",
                1,
                "OldTheme");

            _repoMock.Setup(x =>
                x.GetById(task.Id))
                .ReturnsAsync(task);

            var request = new UpdateInterviewTaskRequest(
                "New",
                5,
                "Algorithms");

            var result = await _controller.Update(
                task.Id,
                request);

            result.Content.Should().Be("New");
            result.Level.Should().Be(5);
            result.Theme.Should().Be("Algorithms");

            _repoMock.Verify(
                x => x.Update(task),
                Times.Once);
        }

        [Fact]
        public async Task Update_NoEntity_ShouldThrow()
        {
            _repoMock.Setup(x =>
                x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((InterviewTask?)null);

            var request = new UpdateInterviewTaskRequest(
                "New",
                1,
                "Theme");

            Func<Task> act = async () =>
                await _controller.Update(
                    Guid.NewGuid(),
                    request);

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }

        [Fact]
        public async Task Update_InvalidDifficulty_ShouldThrow()
        {
            var task = new InterviewTask(
                "Old",
                1,
                "Theme");

            _repoMock.Setup(x =>
                x.GetById(task.Id))
                .ReturnsAsync(task);

            var request = new UpdateInterviewTaskRequest(
                "New",
                -1,
                "Theme");

            Func<Task> act = async () =>
                await _controller.Update(
                    task.Id,
                    request);

            await act.Should()
                .ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task Delete_ShouldDeleteTask()
        {
            var task = new InterviewTask(
                "Task",
                1,
                "Theme");

            _repoMock.Setup(x =>
                x.GetById(task.Id))
                .ReturnsAsync(task);

            await _controller.Delete(task.Id);

            _repoMock.Verify(
                x => x.Delete(task.Id),
                Times.Once);
        }

        [Fact]
        public async Task Delete_NoEntity_ShouldThrow()
        {
            _repoMock.Setup(x =>
                x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((InterviewTask?)null);

            Func<Task> act = async () =>
                await _controller.Delete(Guid.NewGuid());

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }

        [Fact]
        public async Task GetWithFilters_ShouldApplyFilters()
        {
            var tasks = new List<InterviewTask>
        {
            new InterviewTask(
                "Task1",
                3,
                "Algorithms"),

            new InterviewTask(
                "Task2",
                3,
                "Algorithms")
        };

            _repoMock.Setup(x =>
                x.GetWithFilters(
                    It.IsAny<IEnumerable<IInterviewTaskFilter>>()))
                .ReturnsAsync(tasks);

            var result = await _controller.GetWtihFilters(
                3,
                "Algorithms");

            result.Should().HaveCount(2);

            _repoMock.Verify(
                x => x.GetWithFilters(
                    It.Is<IEnumerable<IInterviewTaskFilter>>(
                        f => f.Count() == 2)),
                Times.Once);
        }

        [Fact]
        public async Task GetWithFilters_WithoutFilters_ShouldPassEmptyCollection()
        {
            _repoMock.Setup(x =>
                x.GetWithFilters(
                    It.IsAny<IEnumerable<IInterviewTaskFilter>>()))
                .ReturnsAsync(new List<InterviewTask>());

            await _controller.GetWtihFilters(
                null,
                null);

            _repoMock.Verify(
                x => x.GetWithFilters(
                    It.Is<IEnumerable<IInterviewTaskFilter>>(
                        f => !f.Any())),
                Times.Once);
        }
    }
}
