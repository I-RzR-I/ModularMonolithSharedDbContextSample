// ***********************************************************************
//  Assembly         : MMDbConnect.DataTestV1
//  Author           : RzR
//  Created On       : 2026-03-28 11:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-29 21:03
// ***********************************************************************
//  <copyright file="InMemoryTestBase.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.MMCoreInfrastructure.Infrastructure;

#endregion

namespace DataTestV1.Infrastructure
{
    public abstract class InMemoryTestBase
    {
        private SqliteConnection _connection = null!;

        protected AppDbContext DbContext { get; private set; } = null!;

        [TestInitialize]
        public void BaseInitialize()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            DbContext = new AppDbContext(options);

            // EnsureCreated creates every table defined in OnModelCreating —
            // including cross-module FK configuration — without needing migrations.
            DbContext.Database.EnsureCreated();
        }

        [TestCleanup]
        public void BaseCleanup()
        {
            DbContext.Dispose();
            _connection.Dispose();
        }
    }
}