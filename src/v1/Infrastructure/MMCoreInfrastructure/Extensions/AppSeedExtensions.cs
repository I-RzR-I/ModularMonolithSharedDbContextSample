// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-03-28 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-28 18:27
// ***********************************************************************
//  <copyright file="AppSeedExtensions.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System.Threading;
using System.Threading.Tasks;
using DocumentService.Infrastructure.Seed;
using IdentityService.Infrastructure.Seed;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

#endregion

namespace MMDbConnect.MMCoreInfrastructure.Extensions
{
    public static class AppSeedExtensions
    {
        public static async Task SeedDatabaseAsync(this WebApplication app,
            CancellationToken cancellationToken = default)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var sp = scope.ServiceProvider;

            var identitySeeder = sp.GetRequiredService<IdentityDataSeeder>();
            await identitySeeder.SeedAsync(cancellationToken);

            var documentSeeder = sp.GetRequiredService<DocumentDataSeeder>();
            await documentSeeder.SeedAsync(IdentityDataSeeder.WellKnownUserIds, cancellationToken);
        }
    }
}