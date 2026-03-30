// ***********************************************************************
//  Assembly         : MMDbConnect.DocumentService
//  Author           : RzR
//  Created On       : 2026-03-29 18:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-29 21:15
// ***********************************************************************
//  <copyright file="DocumentDbContextAdapter.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System.Threading;
using System.Threading.Tasks;
using DocumentService.Abstractions;
using DocumentService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.Core.Abstractions;

#endregion

namespace DocumentService.Infrastructure
{
    internal sealed class DocumentDbContextAdapter : IDocumentDbContext
    {
        private readonly IMMCoreContext _core;

        public DocumentDbContextAdapter(IMMCoreContext core)
        {
            _core = core;
        }

        public DbSet<DocumentDataModel> Documents
            => _core.SetEntity<DocumentDataModel>();

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _core.AppContext.SaveChangesAsync(cancellationToken);
        }
    }
}