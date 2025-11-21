using Google.Protobuf.WellKnownTypes;
using k8s.Models;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres").WithDataVolume()
    .AddDatabase("medicaldb");

var api = builder.AddProject<Projects.MedicalAPI>("medicalapi")
    .WithReference(postgres)
    .WaitFor(postgres);

builder.AddViteApp(name: "frontend", workingDirectory: "../Frontend")
    .WithReference(api)
    .WaitFor(api)
    .WithNpmPackageInstallation();

builder.Build().Run();
