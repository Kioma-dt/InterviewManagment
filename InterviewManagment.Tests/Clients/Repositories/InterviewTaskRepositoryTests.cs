using FluentAssertions;
using InterviewManagment.API.Clients.Repositories;
using InterviewManagment.DataAccess;
using InterviewManagment.Models.Entities;
using InterviewManagment.Models.InterviewTaskFilters;
using InterviewManagment.Tests.Mocks;
using Microsoft.EntityFrameworkCore;
using Xunit;

using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace InterviewManagment.Tests.Clients.Repositories
{
   

    public class InterviewTasksRepositoryTests
    {
        private DbContextMock CreateContext()
        {
            var options = new DbContextOptionsBuilder<InterviewDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new DbContextMock(options);
        }

        private InterviewTasksRepository CreateRepository(DbContextMock context)
        {
            return new InterviewTasksRepository(context);
        }

        [Fact]
        public async Task GetWithFilters_EmptyFilters_ShouldReturnAllTasks()
        {
            var context = CreateContext();

            context.InterviewersTask.AddRange(
                new InterviewTask("Task1", 1, "Arrays"),
                new InterviewTask("Task2", 3, "Graphs"),
                new InterviewTask("Task3", 5, "DP")
            );

            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var result = await repo.GetWithFilters(
                Enumerable.Empty<IInterviewTaskFilter>());

            result.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetWithFilters_DifficultyFilter_ShouldReturnMatchingTasks()
        {
            var context = CreateContext();

            context.InterviewersTask.AddRange(
                new InterviewTask("Easy", 1, "Arrays"),
                new InterviewTask("Medium", 2, "Graphs"),
                new InterviewTask("Hard", 3, "DP"),
                new InterviewTask("AnotherHard", 3, "Trees")
            );

            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var filters = new List<IInterviewTaskFilter>
        {
            new DifficultyLevelInterviewTaskFilter(3)
        };

            var result = await repo.GetWithFilters(filters);

            result.Should().HaveCount(2);

            result.Should().OnlyContain(
                x => x.DifficultyLevel == 3);
        }

        [Fact]
        public async Task GetWithFilters_ThemeFilter_ShouldReturnMatchingTasks()
        {
            var context = CreateContext();

            context.InterviewersTask.AddRange(
                new InterviewTask("Task1", 1, "Arrays"),
                new InterviewTask("Task2", 2, "Graphs"),
                new InterviewTask("Task3", 3, "Arrays")
            );

            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var filters = new List<IInterviewTaskFilter>
        {
            new ThemeInterviewTaskFilter("Arrays")
        };

            var result = await repo.GetWithFilters(filters);

            result.Should().HaveCount(2);

            result.Should().OnlyContain(
                x => x.Theme == "Arrays");
        }

        [Fact]
        public async Task GetWithFilters_MultipleFilters_ShouldApplyAllFilters()
        {
            var context = CreateContext();

            context.InterviewersTask.AddRange(
                new InterviewTask("Task1", 1, "Arrays"),
                new InterviewTask("Task2", 3, "Arrays"),
                new InterviewTask("Task3", 3, "Graphs"),
                new InterviewTask("Task4", 5, "DP")
            );

            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var filters = new List<IInterviewTaskFilter>
        {
            new ThemeInterviewTaskFilter("Arrays"),
            new DifficultyLevelInterviewTaskFilter(3)
        };

            var result = await repo.GetWithFilters(filters);

            result.Should().HaveCount(1);

            var task = result.First();

            task.Theme.Should().Be("Arrays");
            task.DifficultyLevel.Should().Be(3);
        }

        [Fact]
        public async Task GetWithFilters_NoMatches_ShouldReturnEmptyCollection()
        {
            var context = CreateContext();

            context.InterviewersTask.AddRange(
                new InterviewTask("Task1", 1, "Arrays"),
                new InterviewTask("Task2", 2, "Graphs")
            );

            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var filters = new List<IInterviewTaskFilter>
        {
            new ThemeInterviewTaskFilter("DP")
        };

            var result = await repo.GetWithFilters(filters);

            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetWithFilters_NullFilterCollection_ShouldThrow()
        {
            var context = CreateContext();

            var repo = CreateRepository(context);

            Func<Task> act = async () =>
                await repo.GetWithFilters(null!);

            await act.Should()
                .ThrowAsync<NullReferenceException>();
        }
    }
}
