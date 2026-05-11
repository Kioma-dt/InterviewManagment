using InterviewManagment.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Models.Requstes
{
    public sealed record InterviewResultRequest(List<string> SoftSkils, List<string> HardSkils, bool IsHired)
    {
        public List<string> SoftSkils { get; set; } = SoftSkils;
        public List<string> HardSkils { get; set; } = HardSkils;
        public bool IsHired { get; set; } = IsHired;

        public InterviewResultRequest()
            :this(new List<string>(), new List<string>(), false) { }

        public InterviewResultRequest(InterviewResult? result)
            : this(result?.SoftSkils?.ToList() ?? new List<string>(), result?.HardSkils?.ToList() ?? new List<string>(), result?.IsHired ?? false) { }

       public InterviewResult CreateResult()
        {
            return new InterviewResult(SoftSkils, HardSkils, IsHired);
        }
    }
}
