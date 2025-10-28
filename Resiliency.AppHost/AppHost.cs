using CommunityToolkit.Aspire.Hosting.Dapr;
using System.Collections.Immutable;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.ShippingApp>("shippingapp")
    .WithDaprSidecar(new DaprSidecarOptions
    {
        AppId = "shipping-app",
        AppPort = 5051,
        DaprHttpPort = 3506,
        ResourcesPaths = ImmutableHashSet.Create("../WorkflowDemo/resources")
    });

builder.AddProject<Projects.WorkflowApp>("workflowapp")
    .WithDaprSidecar(new DaprSidecarOptions
    {
        AppId = "workflow-app",
        AppPort = 5049,
        DaprHttpPort = 3504,
        ResourcesPaths = ImmutableHashSet.Create("../WorkflowDemo/resources")
    });

builder.Build().Run();
