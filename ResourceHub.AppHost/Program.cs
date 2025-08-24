using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var db = builder
    .AddPostgres("postgres")
    .AddDatabase("resource-hub-db");

builder.AddProject<ResourceHub_Web_Api>("api")
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();
