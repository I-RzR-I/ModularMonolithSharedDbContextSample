// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-04-06 19:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:57
// ***********************************************************************
//  <copyright file="CrossModuleConfiguration.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Infrastructure.Models;
using IdentityService.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

#endregion

namespace MMCoreInfrastructure.Infrastructure.Configurations
{
    internal class CrossModuleConfiguration : IEntityTypeConfiguration<DocumentDataModel>
    {
        public void Configure(EntityTypeBuilder<DocumentDataModel> builder)
        {
            // Cross-module FK: Document.UserId -> identity.Users.Id
            // Configured without a navigation property — modules stay decoupled
            builder.HasOne<UserDataModel>()
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}