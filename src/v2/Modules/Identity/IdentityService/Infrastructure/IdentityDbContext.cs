// ***********************************************************************
//  Assembly         : MMDbConnect.IdentityService
//  Author           : RzR
//  Created On       : 2026-03-27 22:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-27 22:40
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

#endregion

namespace IdentityService.Infrastructure
{
    public class IdentityDbContext : DbContext, IIdentityDbContext
    {
        public DbSet<UserDataModel> Users { get; set; }

        public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("identity");
            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
        }
    }
}