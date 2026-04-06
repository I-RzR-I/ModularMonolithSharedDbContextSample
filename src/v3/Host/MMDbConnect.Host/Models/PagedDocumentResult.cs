// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:32
// ***********************************************************************
//  <copyright file="PagedDocumentResult.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

namespace MMDbConnect.Host.Models
{
    public class PagedDocumentResult
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public string AuthorEmail { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}