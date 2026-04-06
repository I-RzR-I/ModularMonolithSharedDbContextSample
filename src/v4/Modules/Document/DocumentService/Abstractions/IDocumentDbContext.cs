// ***********************************************************************
//  Assembly         : MMDbConnect.DocumentService
//  Author           : RzR
//  Created On       : 2026-04-06 20:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:58
// ***********************************************************************
//  <copyright file="IDocumentDbContext.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System.Threading;
using System.Threading.Tasks;
using DocumentService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

#endregion

namespace DocumentService.Abstractions
{
    public interface IDocumentDbContext
    {
        DbSet<DocumentDataModel> Documents { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}