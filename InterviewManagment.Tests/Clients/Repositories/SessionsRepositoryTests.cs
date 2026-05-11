using FluentAssertions;
using InterviewManagment.API.Clients.Repositories;
using InterviewManagment.DataAccess;
using InterviewManagment.Models.Entities;
using InterviewManagment.Tests.Mocks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace InterviewManagment.Tests.Clients.Repositories
{
    public class SessionsRepositoryTests
    {
        private DbContextMock CreateContext()
        {
            var options = new DbContextOptionsBuilder<InterviewDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new DbContextMock(options);
        }

        private SessionsRepository CreateRepository(DbContextMock context)
        {
            return new SessionsRepository(context);
        }

        [Fact]
        public async Task GetActive_ShouldReturnOnlyActiveSessions()
        {
            var context = CreateContext();

            var s1 = new Session(Guid.NewGuid(), Guid.NewGuid());
            s1.Start();

            var s2 = new Session(Guid.NewGuid(), Guid.NewGuid());

            var s3 = new Session(Guid.NewGuid(), Guid.NewGuid());
            s3.Start();

            context.Sessions.AddRange(s1, s2, s3);

            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var result = await repo.GetActive();

            result.Should().HaveCount(2);
            result.Should().OnlyContain(x => x.IsActive);
        }

        [Fact]
        public async Task GetCompleted_ShouldReturnOnlyCompletedSessions()
        {
            var context = CreateContext();

            var s1 = new Session(Guid.NewGuid(), Guid.NewGuid());
            s1.Start();
            s1.End(new InterviewResult());

            var s2 = new Session(Guid.NewGuid(), Guid.NewGuid());

            var s3 = new Session(Guid.NewGuid(), Guid.NewGuid());
            s3.Start();
            s3.End(new InterviewResult());

            context.Sessions.AddRange(s1, s2, s3);

            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var result = await repo.GetCompleted();

            result.Should().HaveCount(2);
            result.Should().OnlyContain(x => x.IsCompleted);
        }

        [Fact]
        public async Task AddInterviewTask_ShouldAddTaskToSession()
        {
            var context = CreateContext();

            var session = new Session();

            context.Sessions.Add(session);

            await context.SaveChangesAsync();

            var task = new InterviewTask("SomeText", 10, "Some Theme");

            var repo = CreateRepository(context);

            await repo.AddInterviewTask(session.Id, task);

            var updated = await context.Sessions
                .Include(x => x.InterviewTasks)
                .FirstAsync();

            updated.InterviewTasks.Should().HaveCount(1);
        }

        [Fact]
        public async Task AddInterviewTask_NonExistingSession_ShouldNotThrow()
        {
            var context = CreateContext();

            var repo = CreateRepository(context);

            var task = new InterviewTask("SomeText", 10, "Some Theme");

            Func<Task> act = async () =>
                await repo.AddInterviewTask(Guid.NewGuid(), task);

            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task GetInterviewTasks_ShouldReturnTasks()
        {
            var context = CreateContext();

            var session = new Session();

            session.AddInterviewTask(new InterviewTask("SomeText", 10, "Some Theme"));

            session.AddInterviewTask(new InterviewTask("SomeText", 10, "Some Theme"));

            context.Sessions.Add(session);

            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var result = await repo.GetInreviewTasks(session.Id);

            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetInterviewTasks_NonExistingSession_ShouldReturnEmpty()
        {
            var context = CreateContext();

            var repo = CreateRepository(context);

            var result = await repo.GetInreviewTasks(Guid.NewGuid());

            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetResults_ShouldReturnInterviewResult()
        {
            var context = CreateContext();

            var result = new InterviewResult();

            var session = new Session();

            session.SetResult(result);

            context.Sessions.Add(session);

            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var actual = await repo.GetResults(session.Id);

            actual.Should().Be(result);
        }

        [Fact]
        public async Task GetResults_NonExistingSession_ShouldReturnNull()
        {
            var context = CreateContext();

            var repo = CreateRepository(context);

            var result = await repo.GetResults(Guid.NewGuid());

            result.Should().BeNull();
        }
    }
}
