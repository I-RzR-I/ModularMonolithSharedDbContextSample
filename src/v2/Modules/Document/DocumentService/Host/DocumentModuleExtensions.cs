// ***********************************************************************
//  Assembly         : MMDbConnect.DocumentService
//  Author           : RzR
//  Created On       : 2026-03-29 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-29 21:14
// ***********************************************************************
//  <copyright file="DocumentModuleExtensions.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System;
using DocumentService.Abstractions;
using DocumentService.Infrastructure;
using DocumentService.Infrastructure.Configurations;
using DocumentService.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MMDbConnect.Core.Abstractions;

#endregion

namespace DocumentService.Host
{
    public static class DocumentModuleExtensions
    {
        public static IServiceCollection AddDocumentModule(
            this IServiceCollection services,
            Action<DbContextOptionsBuilder> dbOptionsAction)
        {
            services.AddDbContext<DocumentDbContext>(dbOptionsAction);
            services.AddScoped<IDocumentDbContext>(sp => sp.GetRequiredService<DocumentDbContext>());

            return services;
        }

        public static ModelBuilder ApplyDocumentModuleConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new DocumentEntityConfiguration());

            return modelBuilder;
        }

        public static IServiceCollection AddDocumentModuleSeed(this IServiceCollection services)
        {
            services.AddScoped<DocumentDataSeeder>();

            return services;
        }

        public static IServiceCollection AddDocumentModuleServices(this IServiceCollection services)
        {
            services.AddScoped<IDocumentDbContext>(sp =>
                new DocumentDbContextAdapter(sp.GetRequiredService<IMMCoreContext>()));

            return services;
        }
    }
}