// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-04-06 19:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:57
// ***********************************************************************
//  <copyright file="RepositoryServiceExtensions.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Infrastructure;
using IdentityService.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MMCore.Abstractions;
using MMCoreInfrastructure.Infrastructure;

#endregion

namespace MMCoreInfrastructure.Extensions
{
    public static class RepositoryServiceExtensions
    {
        public static IServiceCollection AddRepositoryPattern(
            this IServiceCollection services,
            string connectionString)
        {
            // Register per-module DbContexts (for standalone migrations)
            services.AddDbContext<IdentityDbContext>(options =>
                options.UseNpgsql(connectionString, npgsql =>
                    npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "identity")));

            services.AddDbContext<DocumentDbContext>(options =>
                options.UseNpgsql(connectionString, npgsql =>
                    npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "doc")));

            // Register AppDbContext (shared runtime context)
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString, npgsql =>
                    npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "app")));

            // Register generic repository
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // Register UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Provide DbContext for Repository constructor
            services.AddScoped<DbContext>(sp => sp.GetRequiredService<AppDbContext>());

            return services;
        }
    }
}