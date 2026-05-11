using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using InterviewManagment.API.Controllers;
using Microsoft.AspNetCore.Identity.Data;

namespace InterviewManagment.API.Api
{
    public static class UsersAPI
    {
        public static RouteGroupBuilder MapUsersApi(this RouteGroupBuilder groups)
        {
            groups
                .MapPost("users/register", UsersAPI.HandleRegister)
                .WithName("RegisterUser")
                .WithDisplayName("Register User")
                .WithTags(["users"])
                .WithDescription("Register a user with specific role");

            groups
                .MapPost("users/login", UsersAPI.HandleLogIn)
                .WithName("LoginUser")
                .WithDisplayName("LoginUser")
                .WithTags(["users"])
                .WithDescription("Logs in and returns jwt token");
            return groups;
        }
        
        public static async Task<
            Results<Ok<Success<UserToken>>, UnauthorizedHttpResult, BadRequest<Status>, InternalServerError<Status>>
        > HandleLogIn(
            [FromServices] UsersController controller,
            [FromBody] UserLoginRequest request)
        {
            try
            {
               var token = await controller.Login(request);
                return TypedResults.Ok(
                    new Success<UserToken>(200, "user token", token));
            }
            catch (UnauthorizedAccessException)
            {
                return TypedResults.Unauthorized();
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

        public static async Task<
            Results<Ok<Success<User>>, BadRequest<Status>, InternalServerError<Status>>
        > HandleRegister(
            [FromServices] UsersController controller,
            [FromBody] UserRegisterRequest request)
        {
            try
            {
                var user = await controller.Register(request);
                return TypedResults.Ok(
                    new Success<User>(200, "user", user));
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

        public static async Task<
            Results<Ok<Success<AvailabilitySlot>>, BadRequest<Status>, InternalServerError<Status>>
        > HandleUpdate(
            [FromServices] AvailabilitySlotsController controller,
            [FromBody] UpdateAvailabilitySlotRequest request,
            Guid id)
        {
            try
            {
                var slot = await controller.Update(id, request);
                return TypedResults.Ok(
                    new Success<AvailabilitySlot>(200, "success", slot));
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

        public static async Task<
            Results<NoContent, BadRequest<Status>, InternalServerError<Status>>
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

        public static async Task<
            Results<Ok<Success<AvailabilitySlot>>, BadRequest<Status>, InternalServerError<Status>>
        > HandleBook(
            [FromServices] AvailabilitySlotsController controller,
            Guid candidateId,
            Guid slotId)
        {
            try
            {
                var slot = await controller.BookSlot(slotId, candidateId);
                return TypedResults.Ok(
                    new Success<AvailabilitySlot>(200, "success", slot));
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

        public static async Task<
            Results<Ok<Success<AvailabilitySlot>>, BadRequest<Status>, InternalServerError<Status>>
        > HandleUnBook(
            [FromServices] AvailabilitySlotsController controller,
            Guid slotId)
        {
            try
            {
                var slot = await controller.UnBookSlot(slotId);
                return TypedResults.Ok(
                    new Success<AvailabilitySlot>(200, "success", slot));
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
