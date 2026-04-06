// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-04-06 21:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:57
// ***********************************************************************
//  <copyright file="CrossModuleEndpoints.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System.Linq;
using DocumentService.Infrastructure.Models;
using IdentityService.Infrastructure.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MMCore.Abstractions;
using MMDbConnect.Host.Models;

#endregion

namespace MMDbConnect.Host.Endpoints;

public static class CrossModuleEndpoints
{
    public static void AddCrossModuleEndpoints(this WebApplication app)
    {
        app.MapGet("/api/documents", async (
                IRepository<DocumentDataModel> docs,
                IRepository<UserDataModel> users) =>
            {
                var result = await (
                    from doc in docs.Query()
                    join user in users.Query() on doc.UserId equals user.Id
                    select new DocumentWithUserDto
                    {
                        DocumentId = doc.Id,
                        Title = doc.Title,
                        UserId = user.Id,
                        UserName = user.UserName,
                        UserEmail = user.Email,
                        CreatedAt = doc.CreatedAt
                    }
                ).ToListAsync();

                return Results.Ok(result);
            })
            .WithName("GetDocumentsWithUser")
            .WithTags("Documents");

        app.MapGet("/api/documents/search", async (
                string userName,
                IRepository<DocumentDataModel> docs,
                IRepository<UserDataModel> users) =>
            {
                var result = await (
                    from doc in docs.Query()
                    join user in users.Query() on doc.UserId equals user.Id
                    where user.UserName.Contains(userName)
                    select new DocumentWithUserDto
                    {
                        DocumentId = doc.Id,
                        Title = doc.Title,
                        UserId = user.Id,
                        UserName = user.UserName,
                        UserEmail = user.Email,
                        CreatedAt = doc.CreatedAt
                    }
                ).ToListAsync();

                return Results.Ok(result);
            })
            .WithName("SearchDocumentsByUser")
            .WithTags("Documents");
    }
}