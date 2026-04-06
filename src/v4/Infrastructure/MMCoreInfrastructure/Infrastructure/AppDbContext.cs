// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-04-06 19:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 22:41
// ***********************************************************************
//  <copyright file="AppDbContext.cs" company="RzR SOFT & TECH">
//   Copyright � RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Host;
using IdentityService.Host;
using Microsoft.EntityFrameworkCore;
using MMCoreInfrastructure.Infrastructure.Configurations;

#endregion

namespace MMCoreInfrastructure.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply module entity configurations
            modelBuilder.ApplyIdentityModuleConfigurations();
            modelBuilder.ApplyDocumentModuleConfigurations();

            // Apply cross-module relationships
            modelBuilder.ApplyConfiguration(new CrossModuleConfiguration());
        }
    }
}