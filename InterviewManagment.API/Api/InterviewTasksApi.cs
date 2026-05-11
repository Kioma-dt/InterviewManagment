using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Globalization;

using InterviewManagment.Models.Responses;
using InterviewManagment.Models.Entities;
using InterviewManagment.API.Controllers;
using Microsoft.AspNetCore.Authorization;

namespace InterviewManagment.API.Api
{
    public static class InterviewTasksAPI
    {
        public static RouteGroupBuilder MapInterviewTasksApi(this RouteGroupBuilder groups)
        {
            groups
                .MapGet("tasks", InterviewTasksAPI.HandleGetAll)
                .WithName("GetTasksWithFilters")
                .WithDisplayName("GetTasksWithFilters")
                .WithTags(["tasks"])
                .WithDescription("Returns all interview tasks that corrsponds filtrs");

            groups
                .MapGet("tasks/{id}", InterviewTasksAPI.HandleGetById)
                .WithName("GetTaskById")
                .WithDisplayName("Get Task By Id")
                .WithTags(["tasks"])
                .WithDescription("Returns interview tasks by its id");

            groups
                .MapPost("tasks", InterviewTasksAPI.HandleCreate)
                .WithName("CreateTask")
                .WithDisplayName("Create Task")
                .WithTags(["tasks"])
                .WithDescription("Create new task");

            groups
                .MapDelete("tasks/{id}", InterviewTasksAPI.HandleDelete)
                .WithName("DeleteTask")
                .WithDisplayName("Delete Task")
                .WithTags(["tasks"])
                .WithDescription("Delete task by it's id");

            groups
                .MapPatch("tasks/{id}", InterviewTasksAPI.HandleUpdate)
                .WithName("UpdateTask")
                .WithDisplayName("Update Task")
                .WithTags(["tasks"])
                .WithDescription("Update task by it's id");

            return groups;
        }


        //[Authorize]
        public static async Task<
            Results<Ok<Success<IEnumerable<InterviewTask>>>, InternalServerError<Status>>
        > HandleGetAll(
            [FromServices] InterviewTasksController controller,
            [FromQuery] int? difficultyLevel,
            [FromQuery] string? theme)
        {
            try
            {
                var response = await controller.GetWtihFilters(difficultyLevel, theme);
                return TypedResults.Ok(
                    new Success<IEnumerable<InterviewTask>>(200, "success", response));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        public static async Task<
            Results<Ok<Success<InterviewTask>>, BadRequest<Status>, InternalServerError<Status>>
        > HandleGetById(
            [FromServices] InterviewTasksController controller,
            Guid id)
        {
            try
            {
                var response = await controller.GetById(id);
                return TypedResults.Ok(
                    new Success<InterviewTask>(200, "success", response));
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
            Results<Created<Success<InterviewTask>>, InternalServerError<Status>>
        > HandleCreate(
            [FromServices] InterviewTasksController controller,
            [FromBody] CreateInterviewTaskRequest request)
        {
            try
            {
               var interviewTask =  await controller.Create(request);
                return TypedResults.Created(
                    "Interview Task",
                    new Success<InterviewTask>(201, "created", interviewTask));
            }
            catch (Exception e)
            {
                return TypedResults.InternalServerError(new Status(500, e.Message));
            }
        }

        public static async Task<
            Results<Ok<Success<InterviewTask>>, BadRequest<Status>, InternalServerError<Status>>
        > HandleUpdate(
            [FromServices] InterviewTasksController controller,
            [FromBody] UpdateInterviewTaskRequest request,
            Guid id)
        {
            try
            {
                var interviewTask = await controller.Update(id, request);
                return TypedResults.Ok(
                    new Success<InterviewTask>(200, "success", interviewTask));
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
            Results<NoContent, BadRequest<Status>, InternalServerError<Status>>
        > HandleDelete(
            [FromServices] InterviewTasksController controller,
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
    }
}
