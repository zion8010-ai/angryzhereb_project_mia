var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.mia3_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.mia3_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
