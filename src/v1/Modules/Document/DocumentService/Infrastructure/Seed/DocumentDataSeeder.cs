// ***********************************************************************
//  Assembly         : MMDbConnect.DocumentService
//  Author           : RzR
//  Created On       : 2026-03-28 11:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-29 21:08
// ***********************************************************************
//  <copyright file="DocumentDataSeeder.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DocumentService.Abstractions;
using DocumentService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

#endregion

namespace DocumentService.Infrastructure.Seed
{
    public class DocumentDataSeeder
    {
        private readonly IDocumentDbContext _db;

        public DocumentDataSeeder(IDocumentDbContext db)
        {
            _db = db;
        }

        public async Task SeedAsync(IReadOnlyList<Guid> userIds, CancellationToken cancellationToken = default)
        {
            if (userIds.Count == 0)
                throw new ArgumentException("At least one userId is required for document seeding.", nameof(userIds));

            if (await _db.Documents.AnyAsync(cancellationToken)) return;

            var owner1 = userIds[0];
            var owner2 = userIds.Count > 1 ? userIds[1] : userIds[0];

            _db.Documents.AddRange(
                new DocumentDataModel
                {
                    Id = new Guid("b2000000-0000-0000-0000-000000000001"),
                    Title = "Getting Started Guide",
                    Content = "This guide walks you through the initial setup of the application.",
                    UserId = owner1,
                    CreatedAt = DateTime.UtcNow
                },
                new DocumentDataModel
                {
                    Id = new Guid("b2000000-0000-0000-0000-000000000002"),
                    Title = "API Reference",
                    Content = "Complete reference documentation for all available API endpoints.",
                    UserId = owner2,
                    CreatedAt = DateTime.UtcNow
                },
                new DocumentDataModel
                {
                    Id = new Guid("b2000000-0000-0000-0000-000000000003"),
                    Title = "Architecture Overview",
                    Content = "High-level overview of the modular monolith architecture and module boundaries.",
                    UserId = owner1,
                    CreatedAt = DateTime.UtcNow
                });

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}