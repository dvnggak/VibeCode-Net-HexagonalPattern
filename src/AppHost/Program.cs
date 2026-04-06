// -----------------------------------------------------------------------------------
// Filename: Program.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------
using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

// Load configuration
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
// Add external connection strings (takes from appsettings.Local.json if present)
var redis = builder.AddConnectionString("redis");
var eventHubs = builder.AddConnectionString("messaging");
var database = builder.AddConnectionString("NetCa");

#if UsePostgreSQL

builder.AddProject("web", "../Web/Web.csproj")
    .WithReference(database)
    .WithReference(redis)
    .WithReference(eventHubs);
#elif UseSqlServer

builder.AddProject("web", "../Web/Web.csproj")
    .WithReference(database)
    .WithReference(redis)
    .WithReference(eventHubs);
#endif

await builder.Build().RunAsync().ConfigureAwait(false);
