// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-03-28 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-28 18:21
// ***********************************************************************
//  <copyright file="AppDbContext.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Abstractions;
using DocumentService.Host;
using DocumentService.Infrastructure.Models;
using IdentityService.Abstractions;
using IdentityService.Host;
using IdentityService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.MMCoreInfrastructure.Infrastructure.Configurations;

#endregion

namespace MMDbConnect.MMCoreInfrastructure.Infrastructure
{
    public class AppDbContext : DbContext,
        IIdentityDbContext,
        IDocumentDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<DocumentDataModel> Documents { get; set; }

        public DbSet<UserDataModel> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Each module owns its own table/column mappings.
            // The extension methods are defined inside the modules themselves.
            modelBuilder
                .ApplyIdentityModuleConfigurations()
                .ApplyDocumentModuleConfigurations();

            // Cross-module relationship: doc.Documents.UserId -> identity.Users.Id
            // This configuration lives here, not inside any module, because it
            // requires knowledge of both modules.
            modelBuilder.ApplyConfiguration(new CrossModuleConfiguration());
        }
    }
}