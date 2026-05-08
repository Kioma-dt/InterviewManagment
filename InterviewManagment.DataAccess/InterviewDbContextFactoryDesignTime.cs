using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InterviewManagment.DataAccess
{
    public class InterviewDbContextFactoryDesignTime : IDesignTimeDbContextFactory<InterviewDbContext>
    {
        public InterviewDbContext CreateDbContext(string[] args)
        {

            var optionsBuilder = new DbContextOptionsBuilder<InterviewDbContext>();

            optionsBuilder.UseMySql(
             "server=localhost;database=interview_db;user=root;password=Kioma220;",
             new MySqlServerVersion(new Version(8, 0, 34))
         );

            return new InterviewDbContext(optionsBuilder.Options);
        }
    }
}
