// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-04-06 21:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:57
// ***********************************************************************
//  <copyright file="DocumentModels.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System;

#endregion

namespace MMDbConnect.Host.Models;

public record CreateDocumentRequest(string Title, string Content, Guid UserId);

public record UpdateDocumentRequest(string Title, string Content);

public class DocumentWithUserDto
{
    public Guid DocumentId { get; set; }
    public string Title { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; }
    public string UserEmail { get; set; }
    public DateTime CreatedAt { get; set; }
}