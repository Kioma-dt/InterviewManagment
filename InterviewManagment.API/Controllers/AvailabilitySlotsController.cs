using InterviewManagment.API.Clients.Repositories.Abstractions;
using InterviewManagment.Models.Entities;

namespace InterviewManagment.API.Controllers
{
    public class AvailabilitySlotsController( IAvailibilitySlotsRepository availibilitySlotsRepository,
        ICandidatesRepository candidatesRepository,
        IInterviewersRepository interviewersRepository)
    {
        private readonly IAvailibilitySlotsRepository _availibilitySlotsRepository = availibilitySlotsRepository;
        private readonly ICandidatesRepository _candidatesRepository = candidatesRepository;
        private readonly IInterviewersRepository _interviewersRepository = interviewersRepository;

        public async Task<SlotResponse> BookSlot(Guid slotId, Guid candidateId)
        {
            var slot = await _availibilitySlotsRepository.GetById(slotId);

            if (slot is null)
            {
                throw new NoEntityExcepion($"No Availability Slot With Id {slotId}");
            }

            var candidate = await _candidatesRepository.GetById(candidateId);

            if (candidate is null)
            {
                throw new NoEntityExcepion($"No Candidate With Id {candidateId}");
            }

            if (!slot.Book(candidateId))
            {
                throw new ArgumentException($"Availabilty Slot is Already Booked");
            }

            await _availibilitySlotsRepository.Update(slot);

            return new SlotResponse(slot.Id,
                slot.InterviewerId,
                slot.CandidateId,
                slot.StartTime,
                slot.EndTime,
                slot.IsBooked);
        }

        public async Task<SlotResponse> UnBookSlot(Guid slotId)
        {
            var slot = await _availibilitySlotsRepository.GetById(slotId);

            if (slot is null)
            {
                throw new NoEntityExcepion($"No Availability Slot With Id {slotId}");
            }

            if (!slot.UnBook())
            {
                throw new ArgumentException($"Availabilty Slot is not Booked yet");
            }

            await _availibilitySlotsRepository.Update(slot);

            return new SlotResponse(slot.Id,
                slot.InterviewerId,
                slot.CandidateId,
                slot.StartTime,
                slot.EndTime,
                slot.IsBooked);
        }

        public async Task<IEnumerable<SlotResponse>> GetAll()
        {
            var slots =  await _availibilitySlotsRepository.GetAll();
            var response  = new List<SlotResponse>();

            foreach (var slot in slots) 
            {
                response.Add(new SlotResponse(slot.Id,
                    slot.InterviewerId,
                    slot.CandidateId,
                    slot.StartTime,
                    slot.EndTime,
                    slot.IsBooked));
            }

            return response;
        }

        public async Task<SlotResponse> Create(CreateAvailabilitySlotRequest request)
        {
            var interviewer = await _interviewersRepository.GetById(request.InterviewerId);

            if (interviewer is null)
            {
                throw new NoEntityExcepion($"No Interview Task With Id {request.InterviewerId}");
            }

            var availabilitySlot = new AvailabilitySlot(request.InterviewerId,
                request.StartTime,
                request.EndTime);

            await _availibilitySlotsRepository.Add(availabilitySlot);

            return new SlotResponse(availabilitySlot.Id,
                availabilitySlot.InterviewerId,
                null,
                availabilitySlot.StartTime,
                availabilitySlot.EndTime,
                availabilitySlot.IsBooked);
        }

        public async Task<SlotResponse> GetById(Guid availabilitySlotId)
        {
            var entity = await _availibilitySlotsRepository.GetById(availabilitySlotId);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Availability Slot With Id {availabilitySlotId}");
            }

            return new SlotResponse(entity.Id,
                entity.InterviewerId,
                entity.CandidateId,
                entity.StartTime,
                entity.EndTime,
                entity.IsBooked);
        }
        public async Task<SlotResponse> Update(Guid id, UpdateAvailabilitySlotRequest request)
        {
            var entity = await _availibilitySlotsRepository.GetById(id);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Availability Slot With Id {id}");
            }

            if(!entity.SetTime(request.StartTime,
                request.EndTime))
            {
                throw new ArgumentException("Wrong Times");
            }

            await _availibilitySlotsRepository.Update(entity);

            return new SlotResponse(entity.Id,
                entity.InterviewerId,
                entity.CandidateId,
                entity.StartTime,
                entity.EndTime,
                entity.IsBooked);
        }

        public async Task Delete(Guid availabilitySlotId)
        {
            var entity = await _availibilitySlotsRepository.GetById(availabilitySlotId);

            if (entity is null)
            {
                throw new NoEntityExcepion($"No Availability Slot With Id {availabilitySlotId}");
            }

            await _availibilitySlotsRepository.Delete(availabilitySlotId);
        }
    }
}
