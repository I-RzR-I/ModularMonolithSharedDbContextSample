// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:31
// ***********************************************************************
//  <copyright file="CrossModuleEndpoints.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Infrastructure.Models;
using IdentityService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.Core.Abstractions;
using MMDbConnect.Host.Models;
using MMDbConnect.Host.Operations;
using PagedListResult;

#endregion

namespace MMDbConnect.Host.Endpoints
{
    public static class CrossModuleEndpoints
    {
        public static void AddCrossModuleEndpoints(this WebApplication app)
        {
            app.MapGet("/documents/with-user", async (IMMCoreContext db) =>
                {
                    var result = await db.SetEntity<DocumentDataModel>()
                        .Join(db.SetEntity<UserDataModel>(),
                            doc => doc.UserId,
                            user => user.Id,
                            (doc, user) => new PagedDocumentResult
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

            app.MapPost("/documents/paged-with-user", async (PagedDocumentQuery request, IMMCoreContext db) =>
                {
                    var result = db.SetEntity<DocumentDataModel>()
                        .Join(db.SetEntity<UserDataModel>(),
                            doc => doc.UserId,
                            user => user.Id,
                            (doc, user) => new PagedDocumentResult
                            {
                                Id = doc.Id,
                                Title = doc.Title,
                                AuthorName = user.UserName,
                                AuthorEmail = user.Email,
                                CreatedAt = doc.CreatedAt
                            });

                    var dataList = await result.GetPagedWithFiltersAsync(request);

                    return Results.Ok(dataList);
                })
                .WithName("GetPagedDocumentsWithUser")
                .WithTags("Documents");
        }
    }
}