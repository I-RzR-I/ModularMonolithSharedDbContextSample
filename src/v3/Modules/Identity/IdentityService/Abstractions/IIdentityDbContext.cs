// ***********************************************************************
//  Assembly         : MMDbConnect.IdentityService
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:32
// ***********************************************************************
//  <copyright file="IIdentityDbContext.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System.Threading;
using System.Threading.Tasks;
using IdentityService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.Core.Abstractions;

#endregion

namespace IdentityService.Abstractions
{
    public interface IIdentityDbContext : IMMCoreContext
    {
        DbSet<UserDataModel> Users { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}