// ***********************************************************************
//  Assembly         : MMDbConnect.IdentityService
//  Author           : RzR
//  Created On       : 2026-03-29 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-29 21:19
// ***********************************************************************
//  <copyright file="IdentityDataSeeder.cs" company="RzR SOFT & TECH">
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
using IdentityService.Abstractions;
using IdentityService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

#endregion

namespace IdentityService.Infrastructure.Seed
{
    public class IdentityDataSeeder
    {
        public static readonly Guid User1Id = new("a1000000-0000-0000-0000-000000000001");

        public static readonly Guid User2Id = new("a1000000-0000-0000-0000-000000000002");

        private readonly IIdentityDbContext _db;

        public IdentityDataSeeder(IIdentityDbContext db)
        {
            _db = db;
        }

        public static IReadOnlyList<Guid> WellKnownUserIds { get; } =
            new[] { User1Id, User2Id };

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            if (await _db.Users.AnyAsync(cancellationToken)) return;

            _db.Users.AddRange(
                new UserDataModel
                {
                    Id = User1Id,
                    UserName = "john.doe",
                    Email = "john@example.com"
                },
                new UserDataModel
                {
                    Id = User2Id,
                    UserName = "jane.smith",
                    Email = "jane@example.com"
                });

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}