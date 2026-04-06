// ***********************************************************************
//  Assembly         : MMDbConnect.DocumentService
//  Author           : RzR
//  Created On       : 2026-04-06 19:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:58
// ***********************************************************************
//  <copyright file="DocumentQueryService.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DocumentService.Infrastructure.Models;
using MMCore.Abstractions;

#endregion

namespace DocumentService.Services
{
    public class DocumentQueryService
    {
        private readonly IRepository<DocumentDataModel> _documentRepository;

        public DocumentQueryService(IRepository<DocumentDataModel> documentRepository)
        {
            _documentRepository = documentRepository;
        }

        public async Task<Guid> CreateDocumentAsync(string title, string content, Guid userId)
        {
            var document = new DocumentDataModel
            {
                Id = Guid.NewGuid(),
                Title = title,
                Content = content,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _documentRepository.Add(document);
            await _documentRepository.SaveChangesAsync();

            return document.Id;
        }

        public async Task<IEnumerable<DocumentDataModel>> GetUserDocumentsAsync(Guid userId)
        {
            return await _documentRepository.FindAsync(d => d.UserId == userId);
        }

        public async Task<IEnumerable<DocumentDataModel>> GetAllAsync()
        {
            return await _documentRepository.GetAllAsync();
        }

        public async Task UpdateDocumentAsync(Guid id, string title, string content)
        {
            var document = await _documentRepository.GetByIdAsync(id);
            if (document == null)
                throw new InvalidOperationException($"Document {id} not found");

            document.Title = title;
            document.Content = content;
            document.UpdatedAt = DateTime.UtcNow;

            _documentRepository.Update(document);
            await _documentRepository.SaveChangesAsync();
        }

        public async Task DeleteDocumentAsync(Guid id)
        {
            var document = await _documentRepository.GetByIdAsync(id);
            if (document == null)
                throw new InvalidOperationException($"Document {id} not found");

            _documentRepository.Remove(document);
            await _documentRepository.SaveChangesAsync();
        }
    }
}

