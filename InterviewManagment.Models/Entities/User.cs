using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Models.Entities
{
    public enum UserRole { Admin, Interviwer, Candidate}
    public class User : Entity
    {
        public User () { }

        public User(string? name, string? passwordHash, UserRole role)
        {
            Name = name;
            PasswordHash = passwordHash;
            Role = role;
        }

        public string? Name { get; private set; }
        public string? PasswordHash { get; private set; }
        public UserRole Role { get; private set; }
    }

    //builder.Entity<User>()
    //.HasDiscriminator<string>("Discriminator")
    //.HasValue<Candidate>("Candidate")
    //.HasValue<Interviewer>("Interviewer");
}
