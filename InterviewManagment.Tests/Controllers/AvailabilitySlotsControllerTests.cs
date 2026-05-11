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
    public class AvailabilitySlotsControllerTests
    {
        private readonly Mock<IAvailibilitySlotsRepository> _slotsRepo;
        private readonly Mock<ICandidatesRepository> _candidatesRepo;
        private readonly Mock<IInterviewersRepository> _interviewersRepo;

        private readonly AvailabilitySlotsController _controller;

        public AvailabilitySlotsControllerTests()
        {
            _slotsRepo = new Mock<IAvailibilitySlotsRepository>();
            _candidatesRepo = new Mock<ICandidatesRepository>();
            _interviewersRepo = new Mock<IInterviewersRepository>();

            _controller = new AvailabilitySlotsController(
                _slotsRepo.Object,
                _candidatesRepo.Object,
                _interviewersRepo.Object);
        }

        [Fact]
        public async Task BookSlot_ShouldBookSlot()
        {
            var slot = new AvailabilitySlot(
                Guid.NewGuid(),
                DateTime.Now,
                DateTime.Now.AddHours(1));

            var candidate = new Candidate("Roman", "hash");

            _slotsRepo.Setup(x =>
                x.GetById(slot.Id))
                .ReturnsAsync(slot);

            _candidatesRepo.Setup(x =>
                x.GetById(candidate.Id))
                .ReturnsAsync(candidate);

            var result = await _controller.BookSlot(
                slot.Id,
                candidate.Id);

            result.IsBooked.Should().BeTrue();

            _slotsRepo.Verify(
                x => x.Update(slot),
                Times.Once);
        }

        [Fact]
        public async Task BookSlot_NoSlot_ShouldThrow()
        {
            _slotsRepo.Setup(x =>
                x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((AvailabilitySlot?)null);

            Func<Task> act = async () =>
                await _controller.BookSlot(
                    Guid.NewGuid(),
                    Guid.NewGuid());

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }

        [Fact]
        public async Task BookSlot_NoCandidate_ShouldThrow()
        {
            var slot = new AvailabilitySlot(
                Guid.NewGuid(),
                DateTime.Now,
                DateTime.Now.AddHours(1));

            _slotsRepo.Setup(x =>
                x.GetById(slot.Id))
                .ReturnsAsync(slot);

            _candidatesRepo.Setup(x =>
                x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((Candidate?)null);

            Func<Task> act = async () =>
                await _controller.BookSlot(
                    slot.Id,
                    Guid.NewGuid());

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }

        [Fact]
        public async Task BookSlot_AlreadyBooked_ShouldThrow()
        {
            var slot = new AvailabilitySlot(
                Guid.NewGuid(),
                DateTime.Now,
                DateTime.Now.AddHours(1));

            var candidate1 = new Candidate("A", "hash");
            var candidate2 = new Candidate("B", "hash");

            slot.Book(candidate1.Id);

            _slotsRepo.Setup(x =>
                x.GetById(slot.Id))
                .ReturnsAsync(slot);

            _candidatesRepo.Setup(x =>
                x.GetById(candidate2.Id))
                .ReturnsAsync(candidate2);

            Func<Task> act = async () =>
                await _controller.BookSlot(
                    slot.Id,
                    candidate2.Id);

            await act.Should()
                .ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task UnBookSlot_ShouldUnBook()
        {
            var slot = new AvailabilitySlot(
                Guid.NewGuid(),
                DateTime.Now,
                DateTime.Now.AddHours(1));

            var candidateId = Guid.NewGuid();

            slot.Book(candidateId);

            _slotsRepo.Setup(x =>
                x.GetById(slot.Id))
                .ReturnsAsync(slot);

            var result = await _controller.UnBookSlot(slot.Id);

            result.IsBooked.Should().BeFalse();

            _slotsRepo.Verify(
                x => x.Update(slot),
                Times.Once);
        }

        [Fact]
        public async Task UnBookSlot_NotBooked_ShouldThrow()
        {
            var slot = new AvailabilitySlot(
                Guid.NewGuid(),
                DateTime.Now,
                DateTime.Now.AddHours(1));

            _slotsRepo.Setup(x =>
                x.GetById(slot.Id))
                .ReturnsAsync(slot);

            Func<Task> act = async () =>
                await _controller.UnBookSlot(slot.Id);

            await act.Should()
                .ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task Create_ShouldCreateSlot()
        {
            var interviewer = new Interviewer("Roman", "hash");

            _interviewersRepo.Setup(x =>
                x.GetById(interviewer.Id))
                .ReturnsAsync(interviewer);

            var request = new CreateAvailabilitySlotRequest(
                interviewer.Id,
                DateTime.Now,
                DateTime.Now.AddHours(1));

            var result = await _controller.Create(request);

            result.Should().NotBeNull();

            _slotsRepo.Verify(
                x => x.Add(It.IsAny<AvailabilitySlot>()),
                Times.Once);
        }

        [Fact]
        public async Task Create_NoInterviewer_ShouldThrow()
        {
            _interviewersRepo.Setup(x =>
                x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((Interviewer?)null);

            var request = new CreateAvailabilitySlotRequest(
                Guid.NewGuid(),
                DateTime.Now,
                DateTime.Now.AddHours(1));

            Func<Task> act = async () =>
                await _controller.Create(request);

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }

        [Fact]
        public async Task Update_WrongTime_ShouldThrow()
        {
            var slot = new AvailabilitySlot(
                Guid.NewGuid(),
                DateTime.Now,
                DateTime.Now.AddHours(1));

            _slotsRepo.Setup(x =>
                x.GetById(slot.Id))
                .ReturnsAsync(slot);

            var request = new UpdateAvailabilitySlotRequest(
                DateTime.Now.AddHours(5),
                DateTime.Now);

            Func<Task> act = async () =>
                await _controller.Update(slot.Id, request);

            await act.Should()
                .ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task Delete_NoEntity_ShouldThrow()
        {
            _slotsRepo.Setup(x =>
                x.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((AvailabilitySlot?)null);

            Func<Task> act = async () =>
                await _controller.Delete(Guid.NewGuid());

            await act.Should()
                .ThrowAsync<NoEntityExcepion>();
        }
    }
}
