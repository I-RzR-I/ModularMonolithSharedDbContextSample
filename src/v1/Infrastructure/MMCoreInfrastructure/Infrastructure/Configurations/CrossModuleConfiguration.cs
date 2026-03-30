// ***********************************************************************
//  Assembly         : MMDbConnect.MMCoreInfrastructure
//  Author           : RzR
//  Created On       : 2026-03-28 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-28 14:27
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

namespace MMDbConnect.MMCoreInfrastructure.Infrastructure.Configurations
{
    public class CrossModuleConfiguration : IEntityTypeConfiguration<DocumentDataModel>
    {
        public void Configure(EntityTypeBuilder<DocumentDataModel> builder)
        {
            builder
                .HasOne<UserDataModel>()
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_doc_Documents_identity_Users")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}