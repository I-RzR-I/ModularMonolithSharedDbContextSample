// ***********************************************************************
//  Assembly         : MMDbConnect.DataTestV1
//  Author           : RzR
//  Created On       : 2026-03-28 11:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-29 21:01
// ***********************************************************************
//  <copyright file="IdentitySeedTests.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DataTestV1.Infrastructure;
using IdentityService.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;

#endregion

namespace DataTestV1.Seed
{
    [TestClass]
    public class IdentitySeedTests : InMemoryTestBase
    {
        [TestMethod]
        public async Task SeedAsync_WhenDatabaseIsEmpty_Inserts2Users()
        {
            var seeder = new IdentityDataSeeder(DbContext);

            await seeder.SeedAsync();

            var count = await DbContext.Users.CountAsync();
            Assert.AreEqual(2, count);
        }

        [TestMethod]
        public async Task SeedAsync_WhenUsersAlreadyExist_DoesNotInsertDuplicates()
        {
            var seeder = new IdentityDataSeeder(DbContext);

            await seeder.SeedAsync();
            await seeder.SeedAsync(); // second call must be a no-op

            var count = await DbContext.Users.CountAsync();
            Assert.AreEqual(2, count);
        }

        [TestMethod]
        public async Task SeedAsync_InsertsUsersWithWellKnownIds()
        {
            var seeder = new IdentityDataSeeder(DbContext);

            await seeder.SeedAsync();

            var user1Exists = await DbContext.Users.AnyAsync(u => u.Id == IdentityDataSeeder.User1Id);
            var user2Exists = await DbContext.Users.AnyAsync(u => u.Id == IdentityDataSeeder.User2Id);

            Assert.IsTrue(user1Exists, "User1 with WellKnownId should exist.");
            Assert.IsTrue(user2Exists, "User2 with WellKnownId should exist.");
        }

        [TestMethod]
        public void WellKnownUserIds_ContainsBothIds()
        {
            CollectionAssert.Contains(
                IdentityDataSeeder.WellKnownUserIds.ToList(),
                IdentityDataSeeder.User1Id);

            CollectionAssert.Contains(
                IdentityDataSeeder.WellKnownUserIds.ToList(),
                IdentityDataSeeder.User2Id);
        }

        [TestMethod]
        public async Task SeedAsync_InsertsExpectedUserNames()
        {
            var seeder = new IdentityDataSeeder(DbContext);

            await seeder.SeedAsync();

            var userNames = await DbContext.Users
                .Select(u => u.UserName)
                .OrderBy(n => n)
                .ToListAsync();

            CollectionAssert.AreEqual(
                new[] { "jane.smith", "john.doe" },
                userNames);
        }

        [TestMethod]
        public async Task SeedAsync_InsertsExpectedEmails()
        {
            var seeder = new IdentityDataSeeder(DbContext);

            await seeder.SeedAsync();

            var emails = await DbContext.Users
                .Select(u => u.Email)
                .OrderBy(e => e)
                .ToListAsync();

            CollectionAssert.AreEqual(
                new[] { "jane@example.com", "john@example.com" },
                emails);
        }

        [TestMethod]
        public async Task SeedAsync_AllUsersHaveNonEmptyEmail()
        {
            var seeder = new IdentityDataSeeder(DbContext);

            await seeder.SeedAsync();

            var hasEmptyEmail = await DbContext.Users.AnyAsync(u => string.IsNullOrEmpty(u.Email));
            Assert.IsFalse(hasEmptyEmail);
        }
    }
}