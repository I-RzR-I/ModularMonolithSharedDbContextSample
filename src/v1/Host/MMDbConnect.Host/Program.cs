// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-03-28 11:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-03-28 20:21
// ***********************************************************************
//  <copyright file="Program.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Host;
using IdentityService.Host;
using MMDbConnect.Host.Endpoints;
using MMDbConnect.MMCoreInfrastructure.Extensions;

#endregion

var builder = WebApplication.CreateBuilder(args);

builder.RegisterDbContexts();
builder.RegisterDbContextServices();

// Register the initial data modules
builder.Services
    .AddIdentityModuleSeed()
    .AddDocumentModuleSeed();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Migrate the database entities
await app.MigrateDatabaseAsync();

// Add initial data
await app.SeedDatabaseAsync();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Endpoints
app.AddIdentityEndpoints();
app.AddDocumentEndpoints();
app.AddCrossModuleEndpoints();


app.Run();