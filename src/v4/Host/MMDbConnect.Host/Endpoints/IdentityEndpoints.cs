// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-04-06 21:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:57
// ***********************************************************************
//  <copyright file="IdentityEndpoints.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System;
using IdentityService.Abstractions;
using IdentityService.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.Host.Models;

#endregion

namespace MMDbConnect.Host.Endpoints;

public static class IdentityEndpoints
{
    public static void AddIdentityEndpoints(this WebApplication app)
    {
        app.MapGet("/api/users", async (IIdentityDbContext db) =>
                await db.Users.ToListAsync())
            .WithName("GetAllUsers")
            .WithTags("Identity");

        app.MapGet("/api/users/{id:guid}", async (Guid id, UserService service) =>
            {
                var user = await service.GetByIdAsync(id);

                return user is not null ? Results.Ok(user) : Results.NotFound();
            })
            .WithName("GetUserById")
            .WithTags("Identity");

        app.MapGet("/api/users/search", async (string term, UserService service) =>
            {
                var users = await service.SearchUsersAsync(term);

                return Results.Ok(users);
            })
            .WithName("SearchUsers")
            .WithTags("Identity");

        app.MapPost("/api/users", async (CreateUserRequest request, UserService service) =>
            {
                try
                {
                    var userId = await service.CreateUserAsync(request.UserName, request.Email, request.Password);

                    return Results.Created($"/api/users/{userId}", new { id = userId });
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("CreateUser")
            .WithTags("Identity");

        app.MapPut("/api/users/{id:guid}", async (Guid id, UpdateUserRequest request, UserService service) =>
            {
                try
                {
                    await service.UpdateUserAsync(id, request.UserName, request.Email);

                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("UpdateUser")
            .WithTags("Identity");

        app.MapDelete("/api/users/{id:guid}", async (Guid id, UserService service) =>
            {
                try
                {
                    await service.DeleteUserAsync(id);

                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("DeleteUser")
            .WithTags("Identity");
    }
}