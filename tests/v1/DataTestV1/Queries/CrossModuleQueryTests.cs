// ***********************************************************************
//  Assembly         : MMDbConnect.DataTestV1
//  Author           : RzR
//  Created On       : 2026-03-28 11:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-29 21:02
// ***********************************************************************
//  <copyright file="CrossModuleQueryTests.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DataTestV1.Infrastructure;
using DocumentService.Abstractions;
using DocumentService.Infrastructure.Seed;
using IdentityService.Abstractions;
using IdentityService.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;

#endregion

namespace DataTestV1.Queries
{
    [TestClass]
    public class CrossModuleQueryTests : InMemoryTestBase
    {
        private async Task SeedAllAsync()
        {
            await new IdentityDataSeeder(DbContext).SeedAsync();
            await new DocumentDataSeeder(DbContext).SeedAsync(IdentityDataSeeder.WellKnownUserIds);
        }

        [TestMethod]
        public async Task JoinDocumentsWithUsers_Returns3Results()
        {
            await SeedAllAsync();

            var results = await DbContext.Documents
                .Join(DbContext.Users,
                    doc => doc.UserId,
                    user => user.Id,
                    (doc, user) => new { doc.Title, user.UserName })
                .ToListAsync();

            Assert.AreEqual(3, results.Count);
        }

        [TestMethod]
        public async Task JoinDocumentsWithUsers_AllResultsHaveNonEmptyAuthorName()
        {
            await SeedAllAsync();

            var hasBlankAuthor = await DbContext.Documents
                .Join(DbContext.Users,
                    doc => doc.UserId,
                    user => user.Id,
                    (doc, user) => user.UserName)
                .AnyAsync(name => string.IsNullOrEmpty(name));

            Assert.IsFalse(hasBlankAuthor);
        }

        [TestMethod]
        public async Task JoinDocumentsWithUsers_AuthorNamesMatchSeededUsers()
        {
            await SeedAllAsync();

            var authorNames = await DbContext.Documents
                .Join(DbContext.Users,
                    doc => doc.UserId,
                    user => user.Id,
                    (doc, user) => user.UserName)
                .Distinct()
                .OrderBy(n => n)
                .ToListAsync();

            CollectionAssert.AreEqual(
                new[] { "jane.smith", "john.doe" },
                authorNames);
        }

        [TestMethod]
        public async Task JoinDocumentsWithUsers_ProjectionIncludesAllExpectedFields()
        {
            await SeedAllAsync();

            var first = await DbContext.Documents
                .Join(DbContext.Users,
                    doc => doc.UserId,
                    user => user.Id,
                    (doc, user) => new
                    {
                        DocumentId = doc.Id,
                        doc.Title,
                        AuthorName = user.UserName,
                        AuthorEmail = user.Email,
                        doc.CreatedAt
                    })
                .FirstAsync();

            Assert.AreNotEqual(Guid.Empty, first.DocumentId);
            Assert.IsFalse(string.IsNullOrEmpty(first.Title));
            Assert.IsFalse(string.IsNullOrEmpty(first.AuthorName));
            Assert.IsFalse(string.IsNullOrEmpty(first.AuthorEmail));
            Assert.AreNotEqual(default(DateTime), first.CreatedAt);
        }

        [TestMethod]
        public async Task JoinDocumentsWithUsers_FilterByUser1_ReturnsOnlyUser1Documents()
        {
            await SeedAllAsync();

            var user1Docs = await DbContext.Documents
                .Where(d => d.UserId == IdentityDataSeeder.User1Id)
                .Join(DbContext.Users,
                    doc => doc.UserId,
                    user => user.Id,
                    (doc, user) => new { doc.Title, user.UserName })
                .ToListAsync();

            Assert.IsTrue(user1Docs.Count > 0);
            Assert.IsTrue(user1Docs.All(r => r.UserName == "john.doe"));
        }

        [TestMethod]
        public async Task JoinDocumentsWithUsers_FilterByUser2_ReturnsOnlyUser2Documents()
        {
            await SeedAllAsync();

            var user2Docs = await DbContext.Documents
                .Where(d => d.UserId == IdentityDataSeeder.User2Id)
                .Join(DbContext.Users,
                    doc => doc.UserId,
                    user => user.Id,
                    (doc, user) => new { doc.Title, user.UserName })
                .ToListAsync();

            Assert.IsTrue(user2Docs.Count > 0);
            Assert.IsTrue(user2Docs.All(r => r.UserName == "jane.smith"));
        }

        [TestMethod]
        public async Task JoinDocumentsWithUsers_WhenNoDocuments_ReturnsEmptyList()
        {
            // Only users seeded — no documents
            await new IdentityDataSeeder(DbContext).SeedAsync();

            var results = await DbContext.Documents
                .Join(DbContext.Users,
                    doc => doc.UserId,
                    user => user.Id,
                    (doc, user) => new { doc.Title, user.UserName })
                .ToListAsync();

            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public async Task JoinDocumentsWithUsers_WhenNoUsers_ReturnsEmptyList()
        {
            // No users seeded — join produces nothing
            var results = await DbContext.Documents
                .Join(DbContext.Users,
                    doc => doc.UserId,
                    user => user.Id,
                    (doc, user) => new { doc.Title, user.UserName })
                .ToListAsync();

            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public async Task IdentityDbContext_Interface_CanReadSeededUsers()
        {
            // Cast AppDbContext to IIdentityDbContext — just as a module service would use it
            IIdentityDbContext identityCtx = DbContext;
            await new IdentityDataSeeder(identityCtx).SeedAsync();

            var count = await identityCtx.Users.CountAsync();
            Assert.AreEqual(2, count);
        }

        [TestMethod]
        public async Task DocumentDbContext_Interface_CanReadSeededDocuments()
        {
            await new IdentityDataSeeder(DbContext).SeedAsync();

            // Cast AppDbContext to IDocumentDbContext — just as a module service would use it
            IDocumentDbContext docCtx = DbContext;
            await new DocumentDataSeeder(docCtx).SeedAsync(IdentityDataSeeder.WellKnownUserIds);

            var count = await docCtx.Documents.CountAsync();
            Assert.AreEqual(3, count);
        }
    }
}