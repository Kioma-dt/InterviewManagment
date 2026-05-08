using Microsoft.EntityFrameworkCore;
using InterviewManagment.Models.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace InterviewManagment.DataAccess.Configurations
{
    public class UsersConfigurations : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<AvailabilitySlot> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.StartTime)
                .IsRequired();

            builder.Property(x => x.EndTime)
                .IsRequired();

            builder.Property(x => x.IsBooked)
                .IsRequired();

            builder.HasOne(x => x.Candidate);

            builder.HasOne(x => x.Interviewer);

            builder.HasIndex(x => x.CandidateId);
            builder.HasIndex(x => x.InterviewerId);
        }

        public void Configure(EntityTypeBuilder<User> builder)
        {

            builder
                .HasDiscriminator<string>("Discriminator")
                .HasValue<Candidate>("Candidate")
                .HasValue<Interviewer>("Interviewer");
        }
    }
}
