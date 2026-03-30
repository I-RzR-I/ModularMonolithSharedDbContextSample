// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-03-28 20:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-28 20:22
// ***********************************************************************
//  <copyright file="CrossModuleEndpoints.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using Microsoft.EntityFrameworkCore;
using MMDbConnect.Host.Models;
using MMDbConnect.Host.Operations;
using MMDbConnect.MMCoreInfrastructure.Infrastructure;
using PagedListResult;
using PagedListResult.DataModels.Enums;

#endregion

namespace MMDbConnect.Host.Endpoints
{
    public static class CrossModuleEndpoints
    {
        public static void AddCrossModuleEndpoints(this WebApplication app)
        {
            app.MapGet("/documents/with-user", async (AppDbContext db) =>
                {
                    var result = await db.Documents
                        .Join(db.Users,
                            doc => doc.UserId,
                            user => user.Id,
                            (doc, user) => new PagedDocumentResult()
                            {
                                Id = doc.Id,
                                Title = doc.Title,
                                AuthorName = user.UserName,
                                AuthorEmail = user.Email,
                                CreatedAt = doc.CreatedAt
                            })
                        .ToListAsync();

                    return Results.Ok(result);
                })
                .WithName("GetDocumentsWithUser")
                .WithTags("Documents");

            app.MapPost("/documents/paged-with-user", async (PagedDocumentQuery request, AppDbContext db) =>
                {
                    var result = db.Documents
                        .Join(db.Users,
                            doc => doc.UserId,
                            user => user.Id,
                            (doc, user) => new PagedDocumentResult()
                            {
                                Id = doc.Id,
                                Title = doc.Title,
                                AuthorName = user.UserName,
                                AuthorEmail = user.Email,
                                CreatedAt = doc.CreatedAt
                            });

                    var dataList = await result.GetPagedWithFiltersAsync(request, null, FilterConditionType.And);

                    return Results.Ok(dataList);
                })
                .WithName("GetPagedDocumentsWithUser")
                .WithTags("Documents");
        }
    }
}