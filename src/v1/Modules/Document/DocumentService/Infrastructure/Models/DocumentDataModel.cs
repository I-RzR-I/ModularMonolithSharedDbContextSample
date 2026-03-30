// ***********************************************************************
//  Assembly         : MMDbConnect.DocumentService
//  Author           : RzR
//  Created On       : 2026-03-28 10:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-29 21:08
// ***********************************************************************
//  <copyright file="DocumentDataModel.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System;

#endregion

namespace DocumentService.Infrastructure.Models
{
    public class DocumentDataModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public Guid UserId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}