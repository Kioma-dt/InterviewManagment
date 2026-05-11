using InterviewManagment.API.Clients.Repositories.Abstractions;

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

        public async Task<IEnumerable<Session>> GetAll()
        {
            return await _sessionsRepository.GetAll();
        }

        public async Task<IEnumerable<Session>> GetActive()
        {
            return await _sessionsRepository.GetActive();
        }
        public async Task<IEnumerable<Session>> GetCompleted()
        {
            return await _sessionsRepository.GetCompleted();
        }

        public async Task<IEnumerable<InterviewTask>> GetInterviewTasks(Guid id)
        {
            var session = await _sessionsRepository.GetById(id);

            if (session is null)
            {
                throw new NoEntityExcepion($"No Session Wtih Id {id}");
            }

            return await _sessionsRepository.GetInreviewTasks(id);
        }

        public async Task<InterviewResult> GetResult(Guid id)
        {
            var session = await _sessionsRepository.GetById(id);

            if (session is null)
            {
                throw new NoEntityExcepion($"No Session Wtih Id {id}");
            }

            if (session.InterviewResult is null)
            {
                throw new ArgumentException($"No Session Results");
            }

            return session.InterviewResult;
        }

        public async Task<Session> Create(CreateSessionRequest request)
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

            return session;
        }

        public async Task<Session> GetById(Guid id)
        {
            var entity = await _sessionsRepository.GetById(id);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Session With Id {id}");
            }

            return entity;
        }

        public async Task<Session> Start(Guid id)
        {
            var session = await _sessionsRepository.GetById(id);

            if (session is null)
            {
                throw new NoEntityExcepion($"No Session Wtih Id {id}");
            }

            session.Start();
            await _sessionsRepository.Update(session);

            return session;
        }

        public async Task<Session> End(Guid id, InterviewResult results)
        {
            var session = await _sessionsRepository.GetById(id);

            if (session is null)
            {
                throw new NoEntityExcepion($"No Session Wtih Id {id}");
            }

            session.End(results);
            await _sessionsRepository.Update(session);

            return session;
        }

        public async Task<InterviewTask> AddTask(Guid id, Guid taskId)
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

            return task;
        }
    }
}
