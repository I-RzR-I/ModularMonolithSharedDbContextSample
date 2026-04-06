// ***********************************************************************
//  Assembly         : MMDbConnect.IdentityService
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:32
// ***********************************************************************
//  <copyright file="IdentityDbContext.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using IdentityService.Abstractions;
using IdentityService.Infrastructure.Configurations;
using IdentityService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.Core.Abstractions;

#endregion

namespace IdentityService.Infrastructure
{
    public class IdentityDbContext : DbContext, IIdentityDbContext
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserDataModel> Users { get; set; }

        DbContext IMMCoreContext.AppContext => this;

        DbSet<TEntity> IMMCoreContext.SetEntity<TEntity>()
        {
            return Set<TEntity>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("identity");
            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
        }
    }
}