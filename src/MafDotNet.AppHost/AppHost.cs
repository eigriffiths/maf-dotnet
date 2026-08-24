var builder = DistributedApplication.CreateBuilder(args);

var app = builder.AddProject<Projects.MafDotNet_Api>("api");

_ = builder.AddDevUI("devui")
    .WithAgentService(app, agents: [new("gandalf")])
    .WaitFor(app);

builder.Build().Run();
