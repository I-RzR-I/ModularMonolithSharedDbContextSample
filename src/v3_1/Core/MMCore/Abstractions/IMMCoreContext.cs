// ***********************************************************************
//  Assembly         : MMDbConnect.MMCore
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:31
// ***********************************************************************
//  <copyright file="IMMCoreContext.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using Microsoft.EntityFrameworkCore;

#endregion

namespace MMDbConnect.Core.Abstractions
{
    public interface IMMCoreContext
    {
        DbContext AppContext { get; }
        DbSet<TEntity> SetEntity<TEntity>() where TEntity : class;
    }
}