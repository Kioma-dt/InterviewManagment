using Microsoft.EntityFrameworkCore;
using InterviewManagment.Models.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace InterviewManagment.DataAccess.Configurations
{
    public class InterviewTasksConfigurations : IEntityTypeConfiguration<InterviewTask>
    {
        public void Configure(EntityTypeBuilder<InterviewTask> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Content)
                .IsRequired();

            builder.Property(x => x.DifficultyLevel)
                .IsRequired();

            //builder.HasMany<Session>("_sessions")
            //    .WithMany();

            //builder.Navigation(x => x.Sessions)
            //    .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_DifficultyLevel_LeftBorder", "`DifficultyLevel` >= 0");
                t.HasCheckConstraint("CK_DifficultyLevel_RightBorder", "`DifficultyLevel` <= 10");

            });
        }
    }
}
