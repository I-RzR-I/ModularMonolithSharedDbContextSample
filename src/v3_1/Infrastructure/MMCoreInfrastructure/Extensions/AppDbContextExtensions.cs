// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:32
// ***********************************************************************
//  <copyright file="AppDbContextExtensions.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Host;
using DocumentService.Infrastructure;
using IdentityService.Host;
using IdentityService.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MMDbConnect.Core;
using MMDbConnect.Core.Abstractions;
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
            builder.Services.AddIdentityModuleServices();
            builder.Services.AddDocumentModuleServices();
            builder.Services.AddScoped<IMMCoreContext>(sp => sp.GetRequiredService<AppDbContext>());

            return builder;
        }
    }
}