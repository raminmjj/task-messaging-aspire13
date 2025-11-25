var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
app.MapSwagger();
app.MapSwaggerUI();
app.MapPost("/tasks", (string title) => {
    Console.WriteLine($"[PRODUCER] Published: {title}");
    return Results.Ok(new { Title = title });
});
app.Run();
