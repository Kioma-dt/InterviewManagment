using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Models.Entities
{
    public class InterviewTask : Entity
    {
        List<Session> _sessions = new();

        public InterviewTask() { }
        public InterviewTask(string? content, int difficultyLevel, string? theme)
        {
            Content = content;
            DifficultyLevel = difficultyLevel;
            Theme = theme;
        }


        public string? Content { get; private set; }

        public int DifficultyLevel { get; private set; }

        public string? Theme { get; private set; }

        public IReadOnlyCollection<Session> Sessions { get => _sessions.AsReadOnly(); }

        public void Update(string? content, int difficultyLevel, string? theme)
        {
            Content = content;
            DifficultyLevel = difficultyLevel;
            Theme = theme;
        }
    }
}
