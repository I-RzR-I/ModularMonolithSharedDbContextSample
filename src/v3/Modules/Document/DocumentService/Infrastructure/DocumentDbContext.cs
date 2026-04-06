// ***********************************************************************
//  Assembly         : MMDbConnect.DocumentService
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:32
// ***********************************************************************
//  <copyright file="DocumentDbContext.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Abstractions;
using DocumentService.Infrastructure.Configurations;
using DocumentService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.Core.Abstractions;

#endregion

namespace DocumentService.Infrastructure
{
    public class DocumentDbContext : DbContext, IDocumentDbContext
    {
        public DocumentDbContext(DbContextOptions<DocumentDbContext> options)
            : base(options)
        {
        }

        public DbSet<DocumentDataModel> Documents { get; set; }

        DbContext IMMCoreContext.AppContext => this;

        DbSet<TEntity> IMMCoreContext.SetEntity<TEntity>()
        {
            return Set<TEntity>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("doc");
            modelBuilder.ApplyConfiguration(new DocumentEntityConfiguration());
        }
    }
}