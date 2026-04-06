// ***********************************************************************
//  Assembly         : MMDbConnect.MMCore
//  Author           : RzR
//  Created On       : 2026-04-06 19:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:57
// ***********************************************************************
//  <copyright file="IUnitOfWork.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System.Threading;
using System.Threading.Tasks;

#endregion

namespace MMCore.Abstractions
{
    /// -------------------------------------------------------------------------------------------------
    /// <summary>
    ///     Unit of Work pattern - manages transactions across multiple repositories.
    /// </summary>
    /// =================================================================================================
    public interface IUnitOfWork
    {
        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Get repository for a specific entity type.
        /// </summary>
        /// <typeparam name="T">Generic type parameter.</typeparam>
        /// <returns>
        ///     An IRepository&lt;T&gt;
        /// </returns>
        /// =================================================================================================
        IRepository<T> Repository<T>() where T : class;

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Save all changes in the current unit of work.
        /// </summary>
        /// <param name="cancellationToken">
        ///     (Optional) A token that allows processing to be cancelled.
        /// </param>
        /// <returns>
        ///     The save changes.
        /// </returns>
        /// =================================================================================================
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Begin explicit transaction.
        /// </summary>
        /// <param name="cancellationToken">
        ///     (Optional) A token that allows processing to be cancelled.
        /// </param>
        /// <returns>
        ///     A Task.
        /// </returns>
        /// =================================================================================================
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Commit transaction.
        /// </summary>
        /// <param name="cancellationToken">
        ///     (Optional) A token that allows processing to be cancelled.
        /// </param>
        /// <returns>
        ///     A Task.
        /// </returns>
        /// =================================================================================================
        Task CommitAsync(CancellationToken cancellationToken = default);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Rollback transaction.
        /// </summary>
        /// <returns>
        ///     A Task.
        /// </returns>
        /// =================================================================================================
        Task RollbackAsync();
    }
}