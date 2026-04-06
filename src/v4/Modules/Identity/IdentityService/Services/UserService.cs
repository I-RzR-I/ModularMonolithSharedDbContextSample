// ***********************************************************************
//  Assembly         : MMDbConnect.IdentityService
//  Author           : RzR
//  Created On       : 2026-04-06 19:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:58
// ***********************************************************************
//  <copyright file="UserService.cs" company="RzR SOFT & TECH">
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
using System.Threading.Tasks;
using IdentityService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using MMCore.Abstractions;

#endregion

namespace IdentityService.Services
{
    public class UserService
    {
        private readonly IRepository<UserDataModel> _userRepository;

        public UserService(IRepository<UserDataModel> userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserDataModel>> GetAllAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<UserDataModel> GetByIdAsync(Guid id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<UserDataModel> GetByUserNameAsync(string userName)
        {
            return await _userRepository.FirstOrDefaultAsync(u => u.UserName == userName);
        }

        public async Task<Guid> CreateUserAsync(string userName, string email, string password)
        {
            var user = new UserDataModel
            {
                Id = Guid.NewGuid(),
                UserName = userName,
                Email = email
            };

            _userRepository.Add(user);
            await _userRepository.SaveChangesAsync();

            return user.Id;
        }

        public async Task UpdateUserAsync(Guid id, string userName, string email)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new InvalidOperationException($"User {id} not found");

            user.UserName = userName;
            user.Email = email;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new InvalidOperationException($"User {id} not found");

            _userRepository.Remove(user);
            await _userRepository.SaveChangesAsync();
        }

        // Complex query using Query() method
        public async Task<IEnumerable<UserDataModel>> SearchUsersAsync(string searchTerm)
        {
            return await _userRepository.Query()
                .Where(u => u.UserName.Contains(searchTerm) || u.Email.Contains(searchTerm))
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }
    }
}