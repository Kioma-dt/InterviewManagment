using InterviewManagment.API.Clients.Repositories;
using InterviewManagment.DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;

using InterviewManagment.Tests.Mocks;

namespace InterviewManagment.Tests.Clients.Repositories
{
    public class GenericRepositoryTests
    {
        private DbContextMock CreateContext()
        {
            var options = new DbContextOptionsBuilder<InterviewDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new DbContextMock(options);
        }

        private Repository<EntityMock> CreateRepository(DbContextMock context)
        {
            return new Repository<EntityMock>(context);
        }

        [Fact]
        public async Task Add_ShouldAddEntity()
        {
            var context = CreateContext();
            var repo = CreateRepository(context);

            var entity = new EntityMock { Name = "Test" };

            await repo.Add(entity);

            context.Set<EntityMock>().Count().Should().Be(1);
        }
        [Fact]
        public async Task Add_NullEntity_ShouldThrow()
        {
            var context = CreateContext();
            var repo = CreateRepository(context);

            Func<Task> act = async () =>
                await repo.Add(null!);

            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async Task GetAll_ShouldReturnAllEntities()
        {
            var context = CreateContext();

            context.Set<EntityMock>().AddRange(
                new EntityMock { Name = "A" },
                new EntityMock { Name = "B" }
            );
            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var result = await repo.GetAll();

            result.Should().HaveCount(2);
        }
        [Fact]
        public async Task GetAll_EmptyDatabase_ShouldReturnEmptyCollection()
        {
            var context = CreateContext();
            var repo = CreateRepository(context);

            var result = await repo.GetAll();

            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetById_ShouldReturnEntity()
        {
            var context = CreateContext();

            var entity = new EntityMock { Name = "Test" };
            context.Add(entity);
            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            var result = await repo.GetById(entity.Id);

            result.Should().NotBeNull();
            result!.Name.Should().Be("Test");
        }

        [Fact]
        public async Task GetById_NonExistingEntity_ShouldReturnNull()
        {
            var context = CreateContext();
            var repo = CreateRepository(context);

            var result = await repo.GetById(Guid.NewGuid());

            result.Should().BeNull();
        }

        [Fact]
        public async Task Delete_ShouldRemoveEntity()
        {
            var context = CreateContext();

            var entity1 = new EntityMock { Name = "Test1" };
            context.Add(entity1);
            var entity2 = new EntityMock { Name = "Test2" };
            context.Add(entity2);
            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            await repo.Delete(entity1.Id);

            context.Set<EntityMock>().Should().HaveCount(1);
        }

        [Fact]
        public async Task Delete_NonExistingEntity_ShouldNotThrow()
        {
            var context = CreateContext();
            var repo = CreateRepository(context);

            var act = async () =>
                await repo.Delete(Guid.NewGuid());

            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task Update_ShouldMarkEntityAsModified()
        {
            var context = CreateContext();

            var entity = new EntityMock { Name = "Old" };
            context.Add(entity);
            await context.SaveChangesAsync();

            var repo = CreateRepository(context);

            entity.Name = "New";

            await repo.Update(entity);

            var updated = context.Set<EntityMock>().First();

            updated.Name.Should().Be("New");
        }
    }
}
