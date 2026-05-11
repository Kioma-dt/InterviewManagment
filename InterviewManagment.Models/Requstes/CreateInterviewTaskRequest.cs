using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Models.Requstes
{
    public sealed record CreateInterviewTaskRequest(string Content, int DifficultyLevel, string? Theme);
}
