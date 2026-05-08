using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Globalization;

using InterviewManagment.Models.Responses;
using InterviewManagment.Models.Entities;
using InterviewManagment.API.Controllers;

namespace InterviewManagment.API.Api
{
    public static class InterviewTasksAPI
    {
        public static RouteGroupBuilder MapInterviewTasksApi(this RouteGroupBuilder groups)
        {
            groups
                .MapGet("tasks", InterviewTasksAPI.HandleGetAll)
                .WithName("GetAllTasks")
                .WithDisplayName("Get All Tasks")
                .WithTags(["tasks"])
                .WithDescription("Returns all interview tasks");

            groups
                .MapGet("tasks/{id}", InterviewTasksAPI.HandleGetById)
                .WithName("GetTaskById")
                .WithDisplayName("Get Task By Id")
                .WithTags(["tasks"])
                .WithDescription("Returns interview tasks by its id");

            groups
                .MapPost("tasks", InterviewTasksAPI.HandleAdd)
                .WithName("AddTask")
                .WithDisplayName("Add Task")
                .WithTags(["tasks"])
                .WithDescription("Add new task");

            groups
                .MapDelete("tasks/{id}", InterviewTasksAPI.HandleDelete)
                .WithName("DeleteTask")
                .WithDisplayName("Delete Task")
                .WithTags(["tasks"])
                .WithDescription("Delete task by it's id");

            groups
                .MapPut("tasks/{id}", InterviewTasksAPI.HandleUpdate)
                .WithName("UpdateTask")
                .WithDisplayName("Update Task")
                .WithTags(["tasks"])
                .WithDescription("Update task by it's id");

            return groups;
        }



        public static async Task<
            Results<Ok<Success<IEnumerable<InterviewTask>>>, InternalServerError<Status>>
        > HandleGetAll(
            [FromServices] InterviewTasksController controller)
        {
            try
            {
                var response = await controller.GetAll();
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
        > HandleAdd(
            [FromServices] InterviewTasksController controller,
            [FromBody] InterviewTask interviewTask)
        {
            try
            {
                await controller.Add(interviewTask);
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
            [FromBody] InterviewTask interviewTask)
        {
            try
            {
                await controller.Update(interviewTask);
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
