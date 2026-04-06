// ***********************************************************************
//  Assembly         : MMDbConnect.IdentityService
//  Author           : RzR
//  Created On       : 2026-04-06 21:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:58
// ***********************************************************************
//  <copyright file="IdentityDbContextFactory.cs" company="RzR SOFT & TECH">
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

namespace IdentityService.Infrastructure.DesignTime
{
    public class IdentityDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
    {
        public IdentityDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<IdentityDbContext>();

            // Use local connection string for development
            optionsBuilder.UseNpgsql(MMCoreInfo.DefaultDbConnection,
                b => b.MigrationsHistoryTable("__EFMigrationsHistory", "identity"));

            return new IdentityDbContext(optionsBuilder.Options);
        }
    }
}