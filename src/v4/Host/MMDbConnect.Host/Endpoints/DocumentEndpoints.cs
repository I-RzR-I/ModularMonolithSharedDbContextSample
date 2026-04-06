// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-04-06 21:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:57
// ***********************************************************************
//  <copyright file="DocumentEndpoints.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System;
using DocumentService.Abstractions;
using DocumentService.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.Host.Models;

#endregion

namespace MMDbConnect.Host.Endpoints;

public static class DocumentEndpoints
{
    public static void AddDocumentEndpoints(this WebApplication app)
    {
        app.MapGet("/api/documents/user/{userId:guid}", async (Guid userId, DocumentQueryService service) =>
            {
                var documents = await service.GetUserDocumentsAsync(userId);

                return Results.Ok(documents);
            })
            .WithName("GetUserDocuments")
            .WithTags("Documents");

        app.MapGet("/api/documents/all", async (IDocumentDbContext db) =>
                await db.Documents.ToListAsync())
            .WithName("GetAllDocuments")
            .WithTags("Documents");

        app.MapPost("/api/documents", async (CreateDocumentRequest request, DocumentQueryService service) =>
            {
                try
                {
                    var documentId = await service.CreateDocumentAsync(request.Title, request.Content, request.UserId);

                    return Results.Created($"/api/documents/{documentId}", new { id = documentId });
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("CreateDocument")
            .WithTags("Documents");

        app.MapPut("/api/documents/{id:guid}",
                async (Guid id, UpdateDocumentRequest request, DocumentQueryService service) =>
                {
                    try
                    {
                        await service.UpdateDocumentAsync(id, request.Title, request.Content);

                        return Results.NoContent();
                    }
                    catch (Exception ex)
                    {
                        return Results.BadRequest(new { error = ex.Message });
                    }
                })
            .WithName("UpdateDocument")
            .WithTags("Documents");

        app.MapDelete("/api/documents/{id:guid}", async (Guid id, DocumentQueryService service) =>
            {
                try
                {
                    await service.DeleteDocumentAsync(id);

                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("DeleteDocument")
            .WithTags("Documents");
    }
}