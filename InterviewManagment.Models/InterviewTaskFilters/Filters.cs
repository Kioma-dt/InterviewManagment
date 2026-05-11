using InterviewManagment.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Models.InterviewTaskFilters
{
    public enum InterviewTaskFilterType { DifficultyLevel, Theme}
    public interface IInterviewTaskFilter
    {
        InterviewTaskFilterType Type { get; }
        Expression<Func<InterviewTask, bool>> Apply();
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

        public Expression<Func<InterviewTask, bool>> Apply()
        {
            var parametr = Expression.Parameter(typeof(InterviewTask), "t");
            var property = Expression.Property(parametr, "DifficultyLevel");
            var constant = Expression.Constant(_level);
            var equal = Expression.Equal(property, constant);
            return Expression.Lambda<Func<InterviewTask, bool>>(equal, parametr);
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


        public Expression<Func<InterviewTask, bool>> Apply()
        {
            var parametr = Expression.Parameter(typeof(InterviewTask), "t");
            var property = Expression.Property(parametr, "Theme");
            var constant = Expression.Constant(_theme);
            var equal = Expression.Equal(property, constant);
            return Expression.Lambda<Func<InterviewTask, bool>>(equal, parametr);
        }
    }
}
