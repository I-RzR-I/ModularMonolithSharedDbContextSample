// ***********************************************************************
//  Assembly         : MMDbConnect.DocumentService
//  Author           : RzR
//  Created On       : 2026-04-06 19:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:58
// ***********************************************************************
//  <copyright file="DocumentModuleExtensions.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Abstractions;
using DocumentService.Infrastructure;
using DocumentService.Infrastructure.Configurations;
using DocumentService.Infrastructure.Seed;
using DocumentService.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

#endregion

namespace DocumentService.Host
{
    public static class DocumentModuleExtensions
    {
        public static IServiceCollection AddDocumentModule(this IServiceCollection services)
        {
            services.AddScoped<IDocumentDbContext>(sp => sp.GetRequiredService<DocumentDbContext>());
            services.AddScoped<DocumentQueryService>();
            services.AddScoped<DocumentDataSeeder>();

            return services;
        }

        public static ModelBuilder ApplyDocumentModuleConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new DocumentEntityConfiguration());

            return modelBuilder;
        }
    }
}

