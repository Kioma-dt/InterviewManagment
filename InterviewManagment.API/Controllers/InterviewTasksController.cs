using InterviewManagment.API.Clients.Repositories.Abstractions;

namespace InterviewManagment.API.Controllers
{
    public class InterviewTasksController(IInterviewTasksRepository interviewTasksRepository)
    {
        private readonly IInterviewTasksRepository _interviewTasksRepository = interviewTasksRepository;
        public async Task<IEnumerable<InterviewTask>> GetAll()
        {
            return await _interviewTasksRepository.GetAll();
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

        public async Task Add(InterviewTask interviewTask)
        {
            //var entity = await _interviewTasksRepository.GetById(interviewTask.Id);

            //if (entity is null)
            //{
            //    throw new NoEntityExcepion($"No Interview Task With Id {interviewTask.Id}");
            //}

            await _interviewTasksRepository.Add(interviewTask);
        }

        public async Task Update(InterviewTask interviewTask)
        {
            var entity = await _interviewTasksRepository.GetById(interviewTask.Id);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Interview Task With Id {interviewTask.Id}");
            }

            await _interviewTasksRepository.Update(interviewTask);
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
