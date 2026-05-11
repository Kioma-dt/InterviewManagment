using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using InterviewManagment.API.Controllers;
using InterviewManagment.Models.Responses.Generic;
using Microsoft.AspNetCore.Authorization;

namespace InterviewManagment.API.Api
{
    public static class AvailabilitySlotsAPI
    {
        public static RouteGroupBuilder MapAvailabilitySlotsApi(this RouteGroupBuilder groups)
        {
            groups
                .MapGet("slots", AvailabilitySlotsAPI.HandleGetAll)
                .WithName("GetAllAvailabilitySlots")
                .WithDisplayName("Get All Availability Slots")
                .WithTags(["slots"])
                .WithDescription("Returns all availability slots");

            groups
                .MapGet("slots/{id}", AvailabilitySlotsAPI.HandleGetById)
                .WithName("GetAllAvailabilitySlotById")
                .WithDisplayName("Get Availability Slot By Id")
                .WithTags(["slots"])
                .WithDescription("Returns availabilty slot by its id");

            groups
                .MapPost("slots", AvailabilitySlotsAPI.HandleCreate)
                .WithName("CreateAvailabilitySlot")
                .WithDisplayName("Create Availability Slot")
                .WithTags(["slots"])
                .WithDescription("Create new avaialability slot");

            groups
                .MapDelete("slots/{id}", AvailabilitySlotsAPI.HandleDelete)
                .WithName("DeleteAvailabilitySlot")
                .WithDisplayName("Delete Availability Slot")
                .WithTags(["slots"])
                .WithDescription("Delete availability slot by it's id");

            groups
                .MapPatch("slots/{id}", AvailabilitySlotsAPI.HandleUpdate)
                .WithName("UpdateAvailabilitySlot")
                .WithDisplayName("Update Availability Slot")
                .WithTags(["slots"])
                .WithDescription("Update availability slots by it's id");

            groups
                .MapPatch("slots/{slotId}/candidate/book/{candidateId}", AvailabilitySlotsAPI.HandleBook)
                .WithName("BookCandidate")
                .WithDisplayName("Book Candidate")
                .WithTags(["slots"])
                .WithDescription("Book candidate to availability slot");

            groups
                .MapPatch("slots/{slotId}/candidate/unbook", AvailabilitySlotsAPI.HandleUnBook)
                .WithName("UnbookCandidate")
                .WithDisplayName("Unbook Candidate")
                .WithTags(["slots"])
                .WithDescription("Unbook candidate from availability slot");

            return groups;
        }

        [Authorize]
        public static async Task<
            Results<Ok<Success<IEnumerable<SlotResponse>>>, 
                UnauthorizedHttpResult,
                ForbidHttpResult,
                InternalServerError<Status>>
        > HandleGetAll(
            [FromServices] AvailabilitySlotsController controller)
        {
            try
            {
                var response = await controller.GetAll();
                return TypedResults.Ok(
                    new Success<IEnumerable<SlotResponse>>(200, "success", response));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        [Authorize]
        public static async Task<
            Results<Ok<Success<SlotResponse>>,
                UnauthorizedHttpResult,
                ForbidHttpResult, 
                BadRequest<Status>, 
                InternalServerError<Status>>
        > HandleGetById(
            [FromServices] AvailabilitySlotsController controller,
            Guid id)
        {
            try
            {
                var response = await controller.GetById(id);
                return TypedResults.Ok(
                    new Success<SlotResponse>(200, "success", response));
            }
            catch (NoEntityExcepion e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        [Authorize(Roles ="interviewer, admin")]
        public static async Task<
            Results<Created<Success<SlotResponse>>,
                UnauthorizedHttpResult,
                ForbidHttpResult, 
                BadRequest<Status>, 
                InternalServerError<Status>>
        > HandleCreate(
            [FromServices] AvailabilitySlotsController controller,
            [FromBody] CreateAvailabilitySlotRequest request)
        {
            try
            {
                var slot = await controller.Create(request);
                return TypedResults.Created(
                    "Interview Task",
                    new Success<SlotResponse>(201, "created", slot));
            }
            catch (NoEntityExcepion e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
            }
            catch (ArgumentException e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        [Authorize(Roles = "interviewer, admin")]
        public static async Task<
            Results<Ok<Success<SlotResponse>>, UnauthorizedHttpResult,
                ForbidHttpResult, 
                BadRequest<Status>,
                InternalServerError<Status>>
        > HandleUpdate(
            [FromServices] AvailabilitySlotsController controller,
            [FromBody] UpdateAvailabilitySlotRequest request,
            Guid id)
        {
            try
            {
                var slot = await controller.Update(id, request);
                return TypedResults.Ok(
                    new Success<SlotResponse>(200, "success", slot));
            }
            catch (NoEntityExcepion e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
            }
            catch (ArgumentException e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        [Authorize(Roles = "interviewer, admin")]
        public static async Task<
            Results<NoContent,
                UnauthorizedHttpResult,
                ForbidHttpResult, 
                BadRequest<Status>, 
                InternalServerError<Status>>
        > HandleDelete(
            [FromServices] AvailabilitySlotsController controller,
            Guid id)
        {
            try
            {
                await controller.Delete(id);
                return TypedResults.NoContent();
            }
            catch (NoEntityExcepion e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        [Authorize(Roles = "candidate, admin")]
        public static async Task<
            Results<Ok<Success<SlotResponse>>, 
                UnauthorizedHttpResult,
                ForbidHttpResult, 
                BadRequest<Status>, 
                InternalServerError<Status>>
        > HandleBook(
            [FromServices] AvailabilitySlotsController controller,
            Guid candidateId,
            Guid slotId)
        {
            try
            {
                var slot = await controller.BookSlot(slotId, candidateId);
                return TypedResults.Ok(
                    new Success<SlotResponse>(200, "success", slot));
            }
            catch (NoEntityExcepion e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
            }
            catch (ArgumentException e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        [Authorize(Roles = "candidate, admin")]
        public static async Task<
            Results<Ok<Success<SlotResponse>>,
                UnauthorizedHttpResult,
                ForbidHttpResult, 
                BadRequest<Status>, 
                InternalServerError<Status>>
        > HandleUnBook(
            [FromServices] AvailabilitySlotsController controller,
            Guid slotId)
        {
            try
            {
                var slot = await controller.UnBookSlot(slotId);
                return TypedResults.Ok(
                    new Success<SlotResponse>(200, "success", slot));
            }
            catch (NoEntityExcepion e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
            }
            catch (ArgumentException e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }
    }
}
