var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.AspireTestingGround_ApiService>("apiservice");

var webFrontend = builder.AddProject<Projects.AspireTestingGround_Web>("webfrontend")
    .WithReference(apiService);

var gateway = builder.AddYarp("gateway")
    .WithHostPort(8081)
    .WithConfiguration(yarp =>
    {
        yarp.AddRoute("/", webFrontend);
    });

builder.Build().Run();
