using Microsoft.AspNetCore.Mvc;
using dotnetapi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapGet("/user", () => "Hello");

app.MapPost("/user", ([FromBody] UserRequest userRequest) =>
{
    return Results.Ok(new { user = userRequest.User, senha = userRequest.Senha });
});

app.Run();
