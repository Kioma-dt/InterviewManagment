using InterviewManagment.DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Tests.Mocks
{
    public class DbContextMock : InterviewDbContext
    {
        public DbContextMock(DbContextOptions<InterviewDbContext> options)
        : base(options)
        {
        }

        public DbSet<EntityMock> TestEntities { get; set; }
    }

}
