// ***********************************************************************
//  Assembly         : MMDbConnect.IdentityService
//  Author           : RzR
//  Created On       : 2026-03-29 18:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-29 21:20
// ***********************************************************************
//  <copyright file="IdentityDbContextAdapter.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System.Threading;
using System.Threading.Tasks;
using IdentityService.Abstractions;
using IdentityService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using MMDbConnect.Core.Abstractions;

#endregion

namespace IdentityService.Infrastructure
{
    internal sealed class IdentityDbContextAdapter : IIdentityDbContext
    {
        private readonly IMMCoreContext _core;

        public IdentityDbContextAdapter(IMMCoreContext core)
        {
            _core = core;
        }

        public DbSet<UserDataModel> Users
            => _core.SetEntity<UserDataModel>();

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _core.AppContext.SaveChangesAsync(cancellationToken);
        }
    }
}