// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:32
// ***********************************************************************
//  <copyright file="IdentityEndpoints.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using IdentityService.Abstractions;
using Microsoft.EntityFrameworkCore;

#endregion

namespace MMDbConnect.Host.Endpoints
{
    public static class IdentityEndpoints
    {
        public static void AddIdentityEndpoints(this WebApplication app)
        {
            app.MapGet("/users", async (IIdentityDbContext db) =>
                    await db.Users.ToListAsync())
                .WithName("GetUsers")
                .WithTags("Identity");
        }
    }
}