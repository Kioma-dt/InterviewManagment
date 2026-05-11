namespace InterviewManagment.Models.Responses
{
    public sealed record UserTokenResponse(string Token, string UserName, string UserRole);
}
