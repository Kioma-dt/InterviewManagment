using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace InterviewManagment.Models.Entities
{

    public class Session : Entity
    {
        List<InterviewTask> _interviewTasks = new();

        public Session() { }

        public Session(Guid candidateId, Guid interviewerId)
        {
            CandidateId = candidateId;
            InterviewerId = interviewerId;
            IsActive = false;
            IsCompleted = false;
        }

        public Guid CandidateId { get; private set; }
        public Candidate? Candidate { get; private set; }

        public Guid InterviewerId { get; private set; }
        public Interviewer? Interviewer { get; private set; }

        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsCompleted { get; private set; } 

        public InterviewResult? InterviewResult { get; private set; }

        public IReadOnlyCollection<InterviewTask> InterviewTasks { get =>  _interviewTasks.AsReadOnly(); }

        public bool Start()
        {
            if (IsActive || IsCompleted)
            {
                return false;
            }

            IsActive = true;
            StartTime = DateTime.Now;

            return true;
        }

        public bool End(InterviewResult result)
        {
            if (!IsActive || IsCompleted) 
            {
                return false;
            }

            IsActive = false;
            IsCompleted = true;
            EndTime = DateTime.Now;
            InterviewResult = result;

            return true;
        }

        public void SetResult(InterviewResult result)
        {
            InterviewResult = result;
        }

        public void AddInterviewTask(InterviewTask task)
        {
            _interviewTasks.Add(task);
        }

    }


  
}
