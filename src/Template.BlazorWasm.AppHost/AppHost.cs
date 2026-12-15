// ReSharper disable StringLiteralTypo
var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("backend", "../Template.BlazorWasm.Backend.Host/Template.BlazorWasm.Backend.Host.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
