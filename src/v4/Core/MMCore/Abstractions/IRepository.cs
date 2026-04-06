// ***********************************************************************
//  Assembly         : MMDbConnect.MMCore
//  Author           : RzR
//  Created On       : 2026-04-06 19:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 22:36
// ***********************************************************************
//  <copyright file="IRepository.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

#endregion

namespace MMCore.Abstractions
{
    /// -------------------------------------------------------------------------------------------------
    /// <summary>
    ///     Interface for repository.
    /// </summary>
    /// <typeparam name="T">Generic type parameter.</typeparam>
    /// =================================================================================================
    public interface IRepository<T> where T : class
    {
        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets by identifier asynchronous.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="cancellationToken">
        ///     (Optional) A token that allows processing to be cancelled.
        /// </param>
        /// <returns>
        ///     The by identifier.
        /// </returns>
        /// =================================================================================================
        Task<T> GetByIdAsync(object id, CancellationToken cancellationToken = default);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets all asynchronous.
        /// </summary>
        /// <param name="cancellationToken">
        ///     (Optional) A token that allows processing to be cancelled.
        /// </param>
        /// <returns>
        ///     all.
        /// </returns>
        /// =================================================================================================
        Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Searches for the first asynchronous.
        /// </summary>
        /// <param name="predicate">The predicate.</param>
        /// <param name="cancellationToken">
        ///     (Optional) A token that allows processing to be cancelled.
        /// </param>
        /// <returns>
        ///     The find.
        /// </returns>
        /// =================================================================================================
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     First or default asynchronous.
        /// </summary>
        /// <param name="predicate">The predicate.</param>
        /// <param name="cancellationToken">
        ///     (Optional) A token that allows processing to be cancelled.
        /// </param>
        /// <returns>
        ///     The first or default.
        /// </returns>
        /// =================================================================================================
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Gets the query.
        /// </summary>
        /// <returns>
        ///     An IQueryable&lt;T&gt;
        /// </returns>
        /// =================================================================================================
        IQueryable<T> Query();

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Adds entity.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        /// =================================================================================================
        void Add(T entity);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Adds a range.
        /// </summary>
        /// <param name="entities">An IEnumerable&lt;T&gt; of items to append to this.</param>
        /// =================================================================================================
        void AddRange(IEnumerable<T> entities);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Updates the given entity.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// =================================================================================================
        void Update(T entity);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes the given entity.
        /// </summary>
        /// <param name="entity">The entity to remove.</param>
        /// =================================================================================================
        void Remove(T entity);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Removes the range described by entities.
        /// </summary>
        /// <param name="entities">The entities.</param>
        /// =================================================================================================
        void RemoveRange(IEnumerable<T> entities);

        /// -------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Saves the changes asynchronous.
        /// </summary>
        /// <param name="cancellationToken">
        ///     (Optional) A token that allows processing to be cancelled.
        /// </param>
        /// <returns>
        ///     The save changes.
        /// </returns>
        /// =================================================================================================
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}