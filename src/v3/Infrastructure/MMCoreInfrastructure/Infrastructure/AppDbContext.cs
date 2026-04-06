// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:32
// ***********************************************************************
//  <copyright file="AppDbContext.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Host;
using IdentityService.Host;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.Core.Abstractions;
using MMDbConnect.MMCoreInfrastructure.Infrastructure.Configurations;

#endregion

namespace MMDbConnect.MMCoreInfrastructure.Infrastructure
{
    public class AppDbContext : DbContext, IMMCoreContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        /// <inheritdoc />
        public DbContext AppContext => this;

        /// <inheritdoc />
        public DbSet<TEntity> SetEntity<TEntity>() where TEntity : class
        {
            return Set<TEntity>();
        }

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