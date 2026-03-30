// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-03-28 20:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-28 20:22
// ***********************************************************************
//  <copyright file="DocumentEndpoints.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Abstractions;
using Microsoft.EntityFrameworkCore;

#endregion

namespace MMDbConnect.Host.Endpoints
{
    public static class DocumentEndpoints
    {
        public static void AddDocumentEndpoints(this WebApplication app)
        {
            app.MapGet("/documents", async (IDocumentDbContext db) =>
                    await db.Documents.ToListAsync())
                .WithName("GetDocuments")
                .WithTags("Documents");
        }
    }
}