namespace InterviewManagment.Models.Responses
{
    public sealed record UserTokenResponse(Guid Id, string Token, string UserName, string UserRole);
}
