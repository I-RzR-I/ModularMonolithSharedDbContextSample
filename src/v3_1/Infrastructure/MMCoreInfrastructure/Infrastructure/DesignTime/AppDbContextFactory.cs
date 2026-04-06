// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:32
// ***********************************************************************
//  <copyright file="AppDbContextFactory.cs" company="RzR SOFT & TECH">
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

namespace MMDbConnect.MMCoreInfrastructure.Infrastructure.DesignTime
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            optionsBuilder.UseNpgsql(MMCoreInfo.DefaultDbConnection,
                b => b.MigrationsHistoryTable("__EFMigrationsHistory", "app"));

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}