// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-03-28 18:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-28 18:27
// ***********************************************************************
//  <copyright file="AppMigrationExtensions.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System.Threading;
using System.Threading.Tasks;
using DocumentService.Infrastructure;
using IdentityService.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

#endregion

namespace MMDbConnect.MMCoreInfrastructure.Extensions
{
    public static class AppMigrationExtensions
    {
        public static async Task MigrateDatabaseAsync(this WebApplication app,
            CancellationToken cancellationToken = default)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var sp = scope.ServiceProvider;

            var identityDb = sp.GetRequiredService<IdentityDbContext>();
            await identityDb.Database.MigrateAsync(cancellationToken);

            var documentDb = sp.GetRequiredService<DocumentDbContext>();
            await documentDb.Database.MigrateAsync(cancellationToken);
        }
    }
}