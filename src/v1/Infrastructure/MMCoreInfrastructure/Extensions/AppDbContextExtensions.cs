// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-03-28 18:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-28 20:22
// ***********************************************************************
//  <copyright file="AppDbContextExtensions.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Abstractions;
using DocumentService.Infrastructure;
using IdentityService.Abstractions;
using IdentityService.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MMDbConnect.Core;
using MMDbConnect.MMCoreInfrastructure.Infrastructure;

#endregion

namespace MMDbConnect.MMCoreInfrastructure.Extensions
{
    public static class AppDbContextExtensions
    {
        public static WebApplicationBuilder RegisterDbContexts(this WebApplicationBuilder builder)
        {
            var connectionString = builder.Configuration.GetConnectionString("Default")
                                   ?? MMCoreInfo.DefaultDbConnection;

            // Module contexts — registered separately so migrations can be applied per-module.
            // Each manages its own schema and its own __EFMigrationsHistory table.
            builder.Services.AddDbContext<IdentityDbContext>(options =>
                options.UseNpgsql(connectionString, npgsql =>
                    npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "identity")));

            builder.Services.AddDbContext<DocumentDbContext>(options =>
                options.UseNpgsql(connectionString, npgsql =>
                    npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "doc")));

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString, npgsql =>
                    npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "app")));

            return builder;
        }

        public static WebApplicationBuilder RegisterDbContextServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IIdentityDbContext>(sp => sp.GetRequiredService<AppDbContext>());
            builder.Services.AddScoped<IDocumentDbContext>(sp => sp.GetRequiredService<AppDbContext>());


            return builder;
        }
    }
}