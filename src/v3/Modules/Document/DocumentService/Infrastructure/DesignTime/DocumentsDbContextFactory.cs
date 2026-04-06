// ***********************************************************************
//  Assembly         : MMDbConnect.DocumentService
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:32
// ***********************************************************************
//  <copyright file="DocumentsDbContextFactory.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MMDbConnect.Core;

#endregion

namespace DocumentService.Infrastructure.DesignTime
{
    public class DocumentsDbContextFactory : IDesignTimeDbContextFactory<DocumentDbContext>
    {
        public DocumentDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DocumentDbContext>();

            optionsBuilder.UseNpgsql(MMCoreInfo.DefaultDbConnection,
                b => b.MigrationsHistoryTable("__EFMigrationsHistory", "doc"));

            return new DocumentDbContext(optionsBuilder.Options);
        }
    }
}