// ***********************************************************************
//  Assembly         : MMDbConnect.IdentityService
//  Author           : RzR
//  Created On       : 2026-03-27 22:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-28 18:40
// ***********************************************************************
//  <copyright file="UserDataModel.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System;

#endregion

namespace IdentityService.Infrastructure.Models
{
    public class UserDataModel
    {
        public Guid Id { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }
    }
}