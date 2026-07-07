var builder = DistributedApplication.CreateBuilder(args);

var ollama = builder.AddOllama("ollama")
                    .WithLifetime(ContainerLifetime.Persistent)
                    .WithDataVolume()
                    .WithOpenWebUI();

var llama3 = ollama.AddModel("llama3.2");

builder.Build().Run();
