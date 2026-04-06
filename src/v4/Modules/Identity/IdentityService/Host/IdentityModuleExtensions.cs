// ***********************************************************************
//  Assembly         : MMDbConnect.IdentityService
//  Author           : RzR
//  Created On       : 2026-04-06 19:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:58
// ***********************************************************************
//  <copyright file="IdentityModuleExtensions.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using IdentityService.Abstractions;
using IdentityService.Infrastructure;
using IdentityService.Infrastructure.Configurations;
using IdentityService.Infrastructure.Seed;
using IdentityService.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

#endregion

namespace IdentityService.Host
{
    public static class IdentityModuleExtensions
    {
        public static IServiceCollection AddIdentityModule(this IServiceCollection services)
        {
            services.AddScoped<IIdentityDbContext>(sp => sp.GetRequiredService<IdentityDbContext>());
            services.AddScoped<UserService>();
            services.AddScoped<IdentityDataSeeder>();

            return services;
        }

        public static ModelBuilder ApplyIdentityModuleConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());

            return modelBuilder;
        }
    }
}