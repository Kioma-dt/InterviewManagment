using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Models.Exceptions
{
    public class NoEntityExcepion : Exception
    {
        public NoEntityExcepion() { }

        public NoEntityExcepion(string message) : base(message) { } 
    }
}
