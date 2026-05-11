using InterviewManagment.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Models.InterviewTaskFilters
{
    public enum InterviewTaskFilterType { DifficultyLevel, Theme}
    public interface IInterviewTaskFilter
    {
        InterviewTaskFilterType Type { get; }
        bool Apply(InterviewTask interviewTask);
    }

    public class DifficultyLevelInterviewTaskFilter
        : IInterviewTaskFilter
    {
        int _level;
        public InterviewTaskFilterType Type { get; } = InterviewTaskFilterType.DifficultyLevel;

        public DifficultyLevelInterviewTaskFilter(int level)
        {
            _level = level; 
        }

        public bool Apply(InterviewTask interviewTask)
        {
            return interviewTask.DifficultyLevel == _level;
        }
    }

    public class ThemeInterviewTaskFilter
        : IInterviewTaskFilter
    {
        public InterviewTaskFilterType Type { get; } = InterviewTaskFilterType.Theme;

        string? _theme;

        public ThemeInterviewTaskFilter(string theme)
        {
            _theme = theme;
        }


        public bool Apply(InterviewTask interviewTask)
        {
            return interviewTask.Theme == _theme;
        }
    }
}
