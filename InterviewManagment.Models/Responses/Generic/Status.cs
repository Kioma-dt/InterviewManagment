using System.Net;

namespace InterviewManagment.Models.Responses.Generic
{
    public sealed record Status(ushort code, string message)
    {
        public Status(HttpStatusCode code, string message)
            : this((ushort)code, message)
        { }
    }
}
