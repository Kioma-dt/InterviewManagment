using Microsoft.EntityFrameworkCore;
using InterviewManagment.Models.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace InterviewManagment.DataAccess.Configurations
{
    public class AvailabilitySlotsConfigurations : IEntityTypeConfiguration<AvailabilitySlot>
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

            builder.HasOne(x => x.Candidate)
                .WithMany()
                .HasForeignKey(x => x.CandidateId);

            builder.HasOne(x => x.Interviewer)
                .WithMany()
                .HasForeignKey(x => x.InterviewerId);

            builder.HasIndex(x => x.CandidateId);
            builder.HasIndex(x => x.InterviewerId);
        }
    }
}
