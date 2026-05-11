using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Models.Responses.Generic
{
    public sealed record Success<T>(ushort code, string message, T data)
    {
        public Success(HttpStatusCode code, string message, T data)
            :this((ushort)code, message, data)
        { }
    }
}
