using InterviewManagment.API.Clients.Repositories.Abstractions;
using InterviewManagment.Models.Entities;
using InterviewManagment.Models.InterviewTaskFilters;

namespace InterviewManagment.API.Controllers
{
    public class InterviewTasksController(IInterviewTasksRepository interviewTasksRepository)
    {
        private readonly IInterviewTasksRepository _interviewTasksRepository = interviewTasksRepository;
        public async Task<IEnumerable<InterviewTaskResponse>> GetWtihFilters(int? level, string? theme)
        {
            var filters = new List<IInterviewTaskFilter>();

            if (level is not null)
            {
                filters.Add(new DifficultyLevelInterviewTaskFilter(level.Value));
            }

            if (theme is not null)
            {
                filters.Add(new ThemeInterviewTaskFilter(theme));
            }

            var interviews = await _interviewTasksRepository.GetWithFilters(filters);
            var response = new List<InterviewTaskResponse>();

            foreach (var interviewTask in interviews) 
            {
                response.Add(new InterviewTaskResponse(interviewTask.Id,
                    interviewTask.Content,
                    interviewTask.DifficultyLevel,
                    interviewTask.Theme));
            }

            return response;
        }
        public async Task<InterviewTaskResponse> GetById(Guid interviewTaskId)
        {
            var entity =  await _interviewTasksRepository.GetById(interviewTaskId);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Interview Task With Id {interviewTaskId}");
            }

            return new InterviewTaskResponse(entity.Id,
                entity.Content,
                    entity.DifficultyLevel,
                    entity.Theme);
        }

        public async Task<InterviewTaskResponse> Create(CreateInterviewTaskRequest request)
        {
            if (request.DifficultyLevel < 0 ||  request.DifficultyLevel > 10)
            {
                throw new ArgumentException("Difficulty Level Shuold be >=0 and <= 10");
            }

            var interviewTask = new InterviewTask(request.Content,
                request.DifficultyLevel,
                request.Theme);
            await _interviewTasksRepository.Add(interviewTask);

            return new InterviewTaskResponse(interviewTask.Id,
                interviewTask.Content,
                     interviewTask.DifficultyLevel,
                     interviewTask.Theme);
        }

        public async Task<InterviewTaskResponse> Update(Guid id, UpdateInterviewTaskRequest request)
        {
            var entity = await _interviewTasksRepository.GetById(id);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Interview Task With Id {id}");
            }

            if (request.DifficultyLevel < 0 || request.DifficultyLevel > 10)
            {
                throw new ArgumentException("Difficulty Level Shuold be >=0 and <= 10");
            }

            entity.Update(request.Content,
                request.DifficultyLevel,
                request.Theme);

            await _interviewTasksRepository.Update(entity);

            return new InterviewTaskResponse(entity.Id,
                entity.Content,
                    entity.DifficultyLevel,
                    entity.Theme);
        }

        public async Task Delete(Guid interviewTaskId)
        {
            var entity = await _interviewTasksRepository.GetById(interviewTaskId);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Interview Task With Id {interviewTaskId}");
            }

            await _interviewTasksRepository.Delete(interviewTaskId);
        }

    }
}
