using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using InterviewManagment.API.Controllers;
using Microsoft.AspNetCore.Identity.Data;
using InterviewManagment.Models.Responses.Generic;

namespace InterviewManagment.API.Api
{
    public static class UsersAPI
    {
        public static RouteGroupBuilder MapUsersApi(this RouteGroupBuilder groups)
        {
            groups
                .MapPost("user/register", UsersAPI.HandleRegister)
                .WithName("RegisterUser")
                .WithDisplayName("Register User")
                .WithTags(["users"])
                .WithDescription("Register a user with specific role");

            groups
                .MapPost("user/login", UsersAPI.HandleLogIn)
                .WithName("LoginUser")
                .WithDisplayName("LoginUser")
                .WithTags(["users"])
                .WithDescription("Logs in and returns jwt token");
            return groups;
        }
        
        public static async Task<
            Results<Ok<Success<UserTokenResponse>>, BadRequest<Status>, InternalServerError<Status>>
        > HandleLogIn(
            [FromServices] UsersController controller,
            [FromBody] UserLoginRequest request)
        {
            try
            {
               var token = await controller.Login(request);
                return TypedResults.Ok(
                    new Success<UserTokenResponse>(200, "user token", token));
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
            Results<Ok<Success<UserResponse>>, BadRequest<Status>, InternalServerError<Status>>
        > HandleRegister(
            [FromServices] UsersController controller,
            [FromBody] UserRegisterRequest request)
        {
            try
            {
                var user = await controller.Register(request);
                return TypedResults.Ok(
                    new Success<UserResponse>(200, "user", user));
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
