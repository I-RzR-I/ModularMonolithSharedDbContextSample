// ***********************************************************************
//  Assembly         : MMDbConnect.IdentityService
//  Author           : RzR
//  Created On       : 2026-03-28 18:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-28 18:40
// ***********************************************************************
//  <copyright file="IdentityModuleExtensions.cs" company="RzR SOFT & TECH">
//   Copyright � RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System;
using IdentityService.Abstractions;
using IdentityService.Infrastructure;
using IdentityService.Infrastructure.Configurations;
using IdentityService.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

#endregion

namespace IdentityService.Host
{
    public static class IdentityModuleExtensions
    {
        public static IServiceCollection AddIdentityContextModule(
            this IServiceCollection services,
            Action<DbContextOptionsBuilder> dbOptionsAction)
        {
            services.AddDbContext<IdentityDbContext>(dbOptionsAction);
            services.AddScoped<IIdentityDbContext>(sp => sp.GetRequiredService<IdentityDbContext>());

            return services;
        }

        public static ModelBuilder ApplyIdentityModuleConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());

            return modelBuilder;
        }

        public static IServiceCollection AddIdentityModuleSeed(this IServiceCollection services)
        {
            services.AddScoped<IdentityDataSeeder>();

            return services;
        }

        public static IServiceCollection AddIdentityModuleServices(this IServiceCollection services)
        {
            services.AddScoped<IIdentityDbContext>(sp =>
                new IdentityDbContextAdapter(sp.GetRequiredService<MMDbConnect.Core.Abstractions.IMMCoreContext>()));

            return services;
        }
    }
}