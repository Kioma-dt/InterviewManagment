using FluentAssertions;
using InterviewManagment.API.Clients.Repositories.Abstractions;
using InterviewManagment.API.Controllers;
using InterviewManagment.Models.Entities;
using InterviewManagment.Models.Exceptions;
using InterviewManagment.Models.Requstes;
using Moq;
using Xunit;

namespace InterviewManagment.Tests.Controllers
{
    public class SessionsControllerTests
    {
        private readonly Mock<ISessionsRepository> _sessionsRepo = new();
        private readonly Mock<ICandidatesRepository> _candidatesRepo = new();
        private readonly Mock<IInterviewersRepository> _interviewersRepo = new();
        private readonly Mock<IInterviewTasksRepository> _tasksRepo = new();

        private SessionsController Create()
            => new SessionsController(
                _sessionsRepo.Object,
                _candidatesRepo.Object,
                _interviewersRepo.Object,
                _tasksRepo.Object);

        [Fact]
        public async Task Create_ShouldCreateSession()
        {
            var interviewer = new Interviewer("A", "hash");
            var candidate = new Candidate("B", "hash");

            _interviewersRepo.Setup(x => x.GetById(interviewer.Id))
                .ReturnsAsync(interviewer);

            _candidatesRepo.Setup(x => x.GetById(candidate.Id))
                .ReturnsAsync(candidate);

            var controller = Create();

            var request = new CreateSessionRequest(
                interviewer.Id,
                candidate.Id);

            var result = await controller.Create(request);

            result.Should().NotBeNull();

            _sessionsRepo.Verify(x =>
                x.Add(It.IsAny<Session>()),
                Times.Once);
        }

        [Fact]
        public async Task Create_NoInterviewer_ShouldThrow()
        {
            _interviewersRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((Interviewer?)null);

            var controller = Create();

            var request = new CreateSessionRequest(
                Guid.NewGuid(),
                Guid.NewGuid());

            Func<Task> act = async () =>
                await controller.Create(request);

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }

        [Fact]
        public async Task Start_ShouldStartSession()
        {
            var session = new Session(Guid.NewGuid(), Guid.NewGuid());

            _sessionsRepo.Setup(x => x.GetById(session.Id))
                .ReturnsAsync(session);

            var controller = Create();

            var result = await controller.Start(session.Id);

            result.IsActive.Should().BeTrue();

            _sessionsRepo.Verify(x =>
                x.Update(session),
                Times.Once);
        }

        [Fact]
        public async Task Start_NoSession_ShouldThrow()
        {
            _sessionsRepo.Setup(x =>
                x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((Session?)null);

            var controller = Create();

            Func<Task> act = async () =>
                await controller.Start(Guid.NewGuid());

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }

        [Fact]
        public async Task AddTask_ShouldAddTask()
        {
            var session = new Session(Guid.NewGuid(), Guid.NewGuid());
            var task = new InterviewTask("Task", 1, "Theme");

            _sessionsRepo.Setup(x => x.GetById(session.Id))
                .ReturnsAsync(session);

            _tasksRepo.Setup(x => x.GetById(task.Id))
                .ReturnsAsync(task);

            var controller = Create();

            var result = await controller.AddTask(session.Id, task.Id);

            result.Should().NotBeNull();

            _sessionsRepo.Verify(x =>
                x.AddInterviewTask(session.Id, task),
                Times.Once);
        }

        [Fact]
        public async Task AddTask_NoSession_ShouldThrow()
        {
            _sessionsRepo.Setup(x =>
                x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((Session?)null);

            var controller = Create();

            Func<Task> act = async () =>
                await controller.AddTask(Guid.NewGuid(), Guid.NewGuid());

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }

        [Fact]
        public async Task AddTask_NoTask_ShouldThrow()
        {
            var session = new Session(Guid.NewGuid(), Guid.NewGuid());

            _sessionsRepo.Setup(x => x.GetById(session.Id))
                .ReturnsAsync(session);

            _tasksRepo.Setup(x => x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((InterviewTask?)null);

            var controller = Create();

            Func<Task> act = async () =>
                await controller.AddTask(session.Id, Guid.NewGuid());

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }
    }
}
