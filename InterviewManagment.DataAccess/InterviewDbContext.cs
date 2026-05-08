using InterviewManagment.DataAccess.Configurations;
using InterviewManagment.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.DataAccess
{
    public class InterviewDbContext(DbContextOptions<InterviewDbContext> options)
        :DbContext(options)
    {
        public DbSet<AvailabilitySlot> AvailabilitySlots { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Interviewer> Interviewers { get; set; }
        public DbSet<InterviewTask> InterviewersTask { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AvailabilitySlotsConfigurations());
            modelBuilder.ApplyConfiguration(new InterviewTasksConfigurations());
            modelBuilder.ApplyConfiguration(new SessionConfiguration());
            modelBuilder.ApplyConfiguration(new UsersConfigurations());

            base.OnModelCreating(modelBuilder);
        }
    }
}
