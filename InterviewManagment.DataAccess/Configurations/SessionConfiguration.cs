using Microsoft.EntityFrameworkCore;
using InterviewManagment.Models.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;
namespace InterviewManagment.DataAccess.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            var converter = new ValueConverter<List<string>, string>(
               v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
               v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null)!
           );

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Candidate)
                .WithMany()
                .HasForeignKey(x => x.CandidateId);

            builder.HasOne(x => x.Interviewer)
                .WithMany()
                .HasForeignKey(x => x.InterviewerId);

            //builder.HasMany<InterviewTask>("_interviewTasks")
            //    .WithMany();

            //builder.Navigation(x => x.InterviewTasks)
            //    .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.OwnsOne(x => x.InterviewResult, result =>
            {
                result.Property(x => x.IsHired);

                ConfigureStringCollection(
                    result.Property<List<string>>("_softSkils")
                        .HasConversion(converter)
                        .HasColumnName("SoftSkills"));

                ConfigureStringCollection(
                    result.Property<List<string>>("_hardSkils")
                        .HasConversion(converter)
                        .HasColumnName("HardSkills"));
            });
        }

        private static void ConfigureStringCollection(
            PropertyBuilder<List<string>> property)
        {
            var converter = new ValueConverter<List<string>, string>(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null)!
            );

            //var comparer = new ValueComparer<List<string>>(
            //    (c1, c2) => c1!.SequenceEqual(c2!),
            //    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            //    c => c.ToList()
            //);

            property
                .HasConversion(converter);
        }
    }
}
