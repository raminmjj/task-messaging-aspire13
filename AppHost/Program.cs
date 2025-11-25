using Aspire.Hosting;
using Aspire.RabbitMQ;
var builder = DistributedApplication.CreateBuilder(args);
var rabbitmq = builder.AddRabbitMQ("rabbitmq").WithManagementPort(15672);
var producer = builder.AddProject<Projects.TaskProducer>("producer").WithReference(rabbitmq).WithExternalHttpEndpoints(port: 5000);
var consumer = builder.AddProject<Projects.TaskConsumer>("consumer").WithReference(rabbitmq);
builder.Build().Run();
