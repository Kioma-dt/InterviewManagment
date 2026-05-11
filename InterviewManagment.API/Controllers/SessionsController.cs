using InterviewManagment.API.Clients.Repositories.Abstractions;
using InterviewManagment.Models.Entities;

namespace InterviewManagment.API.Controllers
{
    public class SessionsController(ISessionsRepository sessionsRepository,
       ICandidatesRepository candidatesRepository,
       IInterviewersRepository interviewersRepository,
       IInterviewTasksRepository interviewTasksRepository)
    {
        private readonly ISessionsRepository _sessionsRepository = sessionsRepository;
        private readonly ICandidatesRepository _candidatesRepository = candidatesRepository;
        private readonly IInterviewersRepository _interviewersRepository = interviewersRepository;
        private readonly IInterviewTasksRepository _interviewTasksRepository = interviewTasksRepository;

        public async Task<IEnumerable<SessionResponse>> GetAll()
        {
            var sessions = await _sessionsRepository.GetAll();
            var response = new List<SessionResponse>();

            foreach (var session in sessions) 
            {
                response.Add(new SessionResponse( session.Id,
                    session.InterviewerId,
                    session.CandidateId,
                    session.StartTime,
                    session.EndTime,
                    session.IsActive,
                    session.IsCompleted,
                    new(session.InterviewResult)));
            }
            return response;
        }

        public async Task<IEnumerable<SessionResponse>> GetActive()
        {
            var sessions = await _sessionsRepository.GetActive();
            var response = new List<SessionResponse>();

            foreach (var session in sessions)
            {
                response.Add(new SessionResponse(session.Id,
                    session.InterviewerId,
                    session.CandidateId,
                    session.StartTime,
                    session.EndTime,
                    session.IsActive,
                    session.IsCompleted,
                    new(session.InterviewResult)));
            }
            return response;
        }
        public async Task<IEnumerable<SessionResponse>> GetCompleted()
        {
            var sessions =  await _sessionsRepository.GetCompleted();

            var response = new List<SessionResponse>();

            foreach (var session in sessions)
            {
                response.Add(new SessionResponse(session.Id,
                    session.InterviewerId,
                    session.CandidateId,
                    session.StartTime,
                    session.EndTime,
                    session.IsActive,
                    session.IsCompleted,
                    new(session.InterviewResult)));
            }
            return response;
        }

        public async Task<IEnumerable<InterviewTaskResponse>> GetInterviewTasks(Guid id)
        {
            var session = await _sessionsRepository.GetById(id);

            if (session is null)
            {
                throw new NoEntityExcepion($"No Session Wtih Id {id}");
            }

            var tasks =  await _sessionsRepository.GetInreviewTasks(id);
            var response = new List<InterviewTaskResponse>();

            foreach (var interviewTask in tasks)
            {
                response.Add(new InterviewTaskResponse(interviewTask.Id,
                    interviewTask.Content,
                    interviewTask.DifficultyLevel,
                    interviewTask.Theme));
            }

            return response;
        }

        //public async Task<InterviewResult> GetResult(Guid id)
        //{
        //    var session = await _sessionsRepository.GetById(id);

        //    if (session is null)
        //    {
        //        throw new NoEntityExcepion($"No Session Wtih Id {id}");
        //    }

        //    if (session.InterviewResult is null)
        //    {
        //        throw new ArgumentException($"No Session Results");
        //    }

        //    return session.InterviewResult;
        //}

        public async Task<SessionResponse> Create(CreateSessionRequest request)
        {
            var interviewer = await _interviewersRepository.GetById(request.InterviewerId);

            if (interviewer is null)
            {
                throw new NoEntityExcepion($"No Interviewer With Id {request.InterviewerId}");
            }

            var candidate = await _candidatesRepository.GetById(request.CandidateId);

            if (candidate is null)
            {
                throw new NoEntityExcepion($"No Candidate With Id {request.CandidateId}");
            }

            var session = new Session(request.CandidateId, 
                request.InterviewerId);

            await _sessionsRepository.Add(session);

            return new SessionResponse(session.Id,
                session.InterviewerId,
                    session.CandidateId,
                    session.StartTime,
                    session.EndTime,
                    session.IsActive,
                    session.IsCompleted,
                    new(session.InterviewResult));
        }

        public async Task<SessionResponse> GetById(Guid id)
        {
            var entity = await _sessionsRepository.GetById(id);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Session With Id {id}");
            }

            return new SessionResponse(entity.Id,
                entity.InterviewerId,
                    entity.CandidateId,
                    entity.StartTime,
                    entity.EndTime,
                    entity.IsActive,
                    entity.IsCompleted,
                    new(entity.InterviewResult));
        }

        public async Task<SessionResponse> Start(Guid id)
        {
            var session = await _sessionsRepository.GetById(id);

            if (session is null)
            {
                throw new NoEntityExcepion($"No Session Wtih Id {id}");
            }

            if (!session.Start())
            {
                throw new ArgumentException("Can't Start Session");
            }
            await _sessionsRepository.Update(session);

            return new SessionResponse(session.Id,
                session.InterviewerId,
                    session.CandidateId,
                    session.StartTime,
                    session.EndTime,
                    session.IsActive,
                    session.IsCompleted,
                    new(session.InterviewResult));
        }

        public async Task<SessionResponse> End(Guid id, InterviewResultRequest results)
        {
            var session = await _sessionsRepository.GetById(id);

            if (session is null)
            {
                throw new NoEntityExcepion($"No Session Wtih Id {id}");
            }

            if (!session.End(new InterviewResult(results.SoftSkils, results.HardSkils, results.IsHired)))
            {
                throw new ArgumentException("Can't Start Session");
            }
            await _sessionsRepository.Update(session);

            return new SessionResponse(session.Id,
                session.InterviewerId,
                    session.CandidateId,
                    session.StartTime,
                    session.EndTime,
                    session.IsActive,
                    session.IsCompleted,
                    new(session.InterviewResult));
        }

        public async Task<InterviewTaskResponse> AddTask(Guid id, Guid taskId)
        {
            var session = await _sessionsRepository.GetById(id);

            if (session is null)
            {
                throw new NoEntityExcepion($"No Session Wtih Id {id}");
            }

            var task = await _interviewTasksRepository.GetById(taskId);

            if (task is null)
            {
                throw new NoEntityExcepion($"No Task Wtih Id {taskId}");
            }

            await _sessionsRepository.AddInterviewTask(id, task);

            return new InterviewTaskResponse(task.Id,
                task.Content,
                    task.DifficultyLevel,
                    task.Theme);
        }
    }
}
