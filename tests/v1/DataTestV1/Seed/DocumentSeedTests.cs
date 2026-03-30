// ***********************************************************************
//  Assembly         : MMDbConnect.DataTestV1
//  Author           : RzR
//  Created On       : 2026-03-28 11:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-29 21:02
// ***********************************************************************
//  <copyright file="DocumentSeedTests.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DataTestV1.Infrastructure;
using DocumentService.Infrastructure.Seed;
using IdentityService.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;

#endregion

namespace DataTestV1.Seed
{
    [TestClass]
    public class DocumentSeedTests : InMemoryTestBase
    {
        private async Task SeedUsersAsync()
        {
            var identitySeeder = new IdentityDataSeeder(DbContext);
            await identitySeeder.SeedAsync();
        }

        [TestMethod]
        public async Task SeedAsync_WhenDatabaseIsEmpty_Inserts3Documents()
        {
            await SeedUsersAsync();
            var seeder = new DocumentDataSeeder(DbContext);

            await seeder.SeedAsync(IdentityDataSeeder.WellKnownUserIds);

            var count = await DbContext.Documents.CountAsync();
            Assert.AreEqual(3, count);
        }

        [TestMethod]
        public async Task SeedAsync_WhenDocumentsAlreadyExist_DoesNotInsertDuplicates()
        {
            await SeedUsersAsync();
            var seeder = new DocumentDataSeeder(DbContext);

            await seeder.SeedAsync(IdentityDataSeeder.WellKnownUserIds);
            await seeder.SeedAsync(IdentityDataSeeder.WellKnownUserIds); // second call must be no-op

            var count = await DbContext.Documents.CountAsync();
            Assert.AreEqual(3, count);
        }

        [TestMethod]
        public async Task SeedAsync_WithEmptyUserIds_ThrowsArgumentException()
        {
            var seeder = new DocumentDataSeeder(DbContext);

            await Assert.ThrowsExceptionAsync<ArgumentException>(() => seeder.SeedAsync(Array.Empty<Guid>()));
        }

        [TestMethod]
        public async Task SeedAsync_AllDocumentsHaveKnownUserId()
        {
            await SeedUsersAsync();
            var seeder = new DocumentDataSeeder(DbContext);

            await seeder.SeedAsync(IdentityDataSeeder.WellKnownUserIds);

            var validUserIds = IdentityDataSeeder.WellKnownUserIds.ToHashSet();
            var allOwned = await DbContext.Documents
                .AllAsync(d => validUserIds.Contains(d.UserId));

            Assert.IsTrue(allOwned, "Every document should be owned by a seeded user.");
        }

        [TestMethod]
        public async Task SeedAsync_DocumentsAreDistributedAcrossBothUsers()
        {
            await SeedUsersAsync();
            var seeder = new DocumentDataSeeder(DbContext);

            await seeder.SeedAsync(IdentityDataSeeder.WellKnownUserIds);

            var distinctOwners = await DbContext.Documents
                .Select(d => d.UserId)
                .Distinct()
                .CountAsync();

            Assert.AreEqual(2, distinctOwners, "Documents should be spread across both seed users.");
        }

        [TestMethod]
        public async Task SeedAsync_AllDocumentsHaveNonEmptyTitle()
        {
            await SeedUsersAsync();
            var seeder = new DocumentDataSeeder(DbContext);

            await seeder.SeedAsync(IdentityDataSeeder.WellKnownUserIds);

            var hasEmptyTitle = await DbContext.Documents.AnyAsync(d => string.IsNullOrEmpty(d.Title));
            Assert.IsFalse(hasEmptyTitle);
        }

        [TestMethod]
        public async Task SeedAsync_AllDocumentsHaveCreatedAtSet()
        {
            await SeedUsersAsync();
            var seeder = new DocumentDataSeeder(DbContext);

            await seeder.SeedAsync(IdentityDataSeeder.WellKnownUserIds);

            var hasDefaultDate = await DbContext.Documents
                .AnyAsync(d => d.CreatedAt == default);
            Assert.IsFalse(hasDefaultDate, "Every document should have a non-default CreatedAt.");
        }

        [TestMethod]
        public async Task SeedAsync_NoDocumentHasUpdatedAtSet()
        {
            await SeedUsersAsync();
            var seeder = new DocumentDataSeeder(DbContext);

            await seeder.SeedAsync(IdentityDataSeeder.WellKnownUserIds);

            var hasUpdatedAt = await DbContext.Documents.AnyAsync(d => d.UpdatedAt != null);
            Assert.IsFalse(hasUpdatedAt, "Seed documents should have UpdatedAt as null.");
        }

        [TestMethod]
        public async Task SeedAsync_SingleUserIdProvided_AllDocumentsAssignedToThatUser()
        {
            await SeedUsersAsync();
            var seeder = new DocumentDataSeeder(DbContext);
            var singleUserId = new[] { IdentityDataSeeder.User1Id };

            await seeder.SeedAsync(singleUserId);

            var allAssignedToUser1 = await DbContext.Documents
                .AllAsync(d => d.UserId == IdentityDataSeeder.User1Id);

            Assert.IsTrue(allAssignedToUser1);
        }
    }
}