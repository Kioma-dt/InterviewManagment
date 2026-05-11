using InterviewManagment.API.Clients.Repositories.Abstractions;
using InterviewManagment.Models.InterviewTaskFilters;

namespace InterviewManagment.API.Controllers
{
    public class InterviewTasksController(IInterviewTasksRepository interviewTasksRepository)
    {
        private readonly IInterviewTasksRepository _interviewTasksRepository = interviewTasksRepository;
        public async Task<IEnumerable<InterviewTask>> GetWtihFilters(int? level, string?theme)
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

            return await _interviewTasksRepository.GetWithFilters(filters);
        }
        public async Task<InterviewTask> GetById(Guid interviewTaskId)
        {
            var entity =  await _interviewTasksRepository.GetById(interviewTaskId);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Interview Task With Id {interviewTaskId}");
            }

            return entity;
        }

        public async Task<InterviewTask> Create(CreateInterviewTaskRequest request)
        {
            //var entity = await _interviewTasksRepository.GetById(interviewTask.Id);

            //if (entity is null)
            //{
            //    throw new NoEntityExcepion($"No Interview Task With Id {interviewTask.Id}");
            //}
            var interviewTask = new InterviewTask(request.Content,
                request.DifficultyLevel,
                request.Theme);
            await _interviewTasksRepository.Add(interviewTask);

            return interviewTask;
        }

        public async Task<InterviewTask> Update(Guid id, UpdateInterviewTaskRequest request)
        {
            var entity = await _interviewTasksRepository.GetById(id);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Interview Task With Id {id}");
            }

            entity.Update(request.Content,
                request.DifficultyLevel,
                request.Theme);

            await _interviewTasksRepository.Update(entity);

            return entity;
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
