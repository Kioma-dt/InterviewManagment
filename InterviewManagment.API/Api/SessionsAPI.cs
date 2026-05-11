using InterviewManagment.API.Controllers;
using InterviewManagment.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace InterviewManagment.API.Api
{
    public static class SessionsAPI
    {
        public static RouteGroupBuilder MapSessionsApi(this RouteGroupBuilder groups)
        {
            groups
                .MapGet("sessions", SessionsAPI.HandleGetAll)
                .WithName("GetAllSessions")
                .WithDisplayName("Get All Sessions")
                .WithTags(["sessions"])
                .WithDescription("Returns all sessions");

            groups
                .MapGet("sessions/active", SessionsAPI.HandleGetActive)
                .WithName("GetAllActiveSessions")
                .WithDisplayName("Get All Active Sessions")
                .WithTags(["sessions"])
                .WithDescription("Returns all active sessions");

            groups
                .MapGet("sessions/completed", SessionsAPI.HandleGetCompleted)
                .WithName("GetAllCompletedSessions")
                .WithDisplayName("Get All Completed Sessions")
                .WithTags(["sessions"])
                .WithDescription("Returns all completed sessions");

            groups
                .MapGet("sessions/{id}", SessionsAPI.HandleGetById)
                .WithName("GetSessionsById")
                .WithDisplayName("Get Sessions By Id")
                .WithTags(["sessions"])
                .WithDescription("Returns session by its id");

            groups
                .MapPost("sessions", SessionsAPI.HandleCreate)
                .WithName("CreateSession")
                .WithDisplayName("Create Sessions")
                .WithTags(["sessions"])
                .WithDescription("Create new session");


            groups
                .MapPatch("sessions/{id}/start", SessionsAPI.HandleStart)
                .WithName("StartSession")
                .WithDisplayName("Start Session")
                .WithTags(["sessions"])
                .WithDescription("Start session by its id");

            groups
                .MapPatch("sessions/{id}/end", SessionsAPI.HandleEnd)
                .WithName("EndSession")
                .WithDisplayName("End Session")
                .WithTags(["sessions"])
                .WithDescription("End session by its id");

            groups
                .MapGet("sessions/{id}/tasks", SessionsAPI.HandleGetTasks)
                .WithName("GetTasks")
                .WithDisplayName("GetTasks")
                .WithTags(["sessions"])
                .WithDescription("Get interview tasks of session");

            groups
                .MapPatch("sessions/{id}/tasks/{taskId}", SessionsAPI.HandleAddTask)
                .WithName("AddTasks")
                .WithDisplayName("AddTasks")
                .WithTags(["sessions"])
                .WithDescription("Add interview task to session");

            return groups;
        }

        [Authorize]
        public static async Task<
            Results<Ok<Success<IEnumerable<SessionResponse>>>,
                UnauthorizedHttpResult,
                ForbidHttpResult,
                InternalServerError<Status>>
        > HandleGetAll(
            [FromServices] SessionsController controller)
        {
            try
            {
                var response = await controller.GetAll();
                return TypedResults.Ok(
                    new Success<IEnumerable<SessionResponse>>(200, "success", response));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        [Authorize]
        public static async Task<
            Results<Ok<Success<IEnumerable<SessionResponse>>>,
                UnauthorizedHttpResult,
                ForbidHttpResult,
                InternalServerError<Status>>
        > HandleGetActive(
            [FromServices] SessionsController controller)
        {
            try
            {
                var response = await controller.GetActive();
                return TypedResults.Ok(
                    new Success<IEnumerable<SessionResponse>>(200, "success", response));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        [Authorize]
        public static async Task<
           Results<Ok<Success<IEnumerable<SessionResponse>>>,
               UnauthorizedHttpResult,
               ForbidHttpResult,
               InternalServerError<Status>>
       > HandleGetCompleted(
           [FromServices] SessionsController controller)
        {
            try
            {
                var response = await controller.GetCompleted();
                return TypedResults.Ok(
                    new Success<IEnumerable<SessionResponse>>(200, "success", response));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        [Authorize]
        public static async Task<
            Results<Ok<Success<SessionResponse>>,
                UnauthorizedHttpResult,
                ForbidHttpResult,
                BadRequest<Status>,
                InternalServerError<Status>>
        > HandleGetById(
            [FromServices] SessionsController controller,
            Guid id)
        {
            try
            {
                var response = await controller.GetById(id);
                return TypedResults.Ok(
                    new Success<SessionResponse>(200, "success", response));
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

        [Authorize(Roles = "interviewer, admin")]
        public static async Task<
            Results<Created<Success<SessionResponse>>,
                UnauthorizedHttpResult,
                ForbidHttpResult,
                BadRequest<Status>,
                InternalServerError<Status>>
        > HandleCreate(
            [FromServices] SessionsController controller,
            [FromBody] CreateSessionRequest request)
        {
            try
            {
                var session = await controller.Create(request);
                return TypedResults.Created(
                    "Interview Task",
                    new Success<SessionResponse>(201, "created", session));
            }
            catch (ArgumentException e)
            {
                return TypedResults.BadRequest(new Status(400, e.Message));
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

        [Authorize(Roles = "interviewer, admin")]
        public static async Task<
            Results<Ok<Success<SessionResponse>>, 
                UnauthorizedHttpResult,
                ForbidHttpResult,
                BadRequest<Status>,
                InternalServerError<Status>>
        > HandleStart(
            [FromServices] SessionsController controller,
            Guid id)
        {
            try
            {
                var session = await controller.Start(id);
                return TypedResults.Ok(
                    new Success<SessionResponse>(200, "success", session));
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
           Results<Ok<Success<SessionResponse>>,
               UnauthorizedHttpResult,
               ForbidHttpResult,
               BadRequest<Status>,
               InternalServerError<Status>>
       > HandleEnd(
           [FromServices] SessionsController controller,
           [FromBody] InterviewResultRequest result,
           Guid id)
        {
            try
            {
                var session = await controller.End(id, result);
                return TypedResults.Ok(
                    new Success<SessionResponse>(200, "success", session));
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
            Results<Ok<Success<IEnumerable<InterviewTaskResponse>>>,
                UnauthorizedHttpResult,
                ForbidHttpResult,
                BadRequest<Status>,
                InternalServerError<Status>>
        > HandleGetTasks(
            [FromServices] SessionsController controller,
            Guid id)
        {
            try
            {
                var response = await controller.GetInterviewTasks(id);
                return TypedResults.Ok(
                    new Success<IEnumerable<InterviewTaskResponse>>(200, "success", response));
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
            Results<Ok<Success<InterviewTaskResponse>>,
                UnauthorizedHttpResult,
                ForbidHttpResult,
                BadRequest<Status>,
                InternalServerError<Status>>
        > HandleAddTask(
            [FromServices] SessionsController controller,
            Guid id,
            Guid taskId)
        {
            try
            {
                var response = await controller.AddTask(id, taskId);
                return TypedResults.Ok(
                    new Success<InterviewTaskResponse>(201, "success", response));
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
