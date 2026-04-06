// ***********************************************************************
//  Assembly         : MMDbConnect.MMDbConnect.Host
//  Author           : RzR
//  Created On       : 2026-04-06 19:04
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 21:57
// ***********************************************************************
//  <copyright file="Program.cs" company="RzR SOFT & TECH">
//   Copyright � RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

#region U S A G E S

using DocumentService.Host;
using IdentityService.Host;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MMCoreInfrastructure.Extensions;
using MMDbConnect.Core;
using MMDbConnect.Host.Endpoints;

#endregion

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register repository pattern for ALL modules
builder.Services.AddRepositoryPattern(
    builder.Configuration.GetConnectionString("Default") ?? MMCoreInfo.DefaultDbConnection);

// Register modules
builder.Services.AddIdentityModule();
builder.Services.AddDocumentModule();

var app = builder.Build();

// Migrate the database entities
await app.MigrateDatabaseAsync();

// Seed initial data
await app.SeedDatabaseAsync();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Endpoints
app.AddIdentityEndpoints();
app.AddDocumentEndpoints();
app.AddCrossModuleEndpoints();

app.Run();