namespace InterviewManagment.Models.Requstes
{
    public sealed record UpdateInterviewTaskRequest(string Content, int DifficultyLevel, string? Theme);
}
