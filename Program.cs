using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using NetConsole;

var builder = Host.CreateApplicationBuilder();

builder.Services.AddScoped<HelloService>();
builder.Services.AddSingleton<HelloService>();

var host = builder.Build();

using var scope1 = host.Services.CreateScope();
using var scope2 = host.Services.CreateScope();

var scoped1 = scope1.ServiceProvider.GetRequiredService<HelloService>();
var scoped2 = scope1.ServiceProvider.GetRequiredService<HelloService>();
var anotherScope = scope2.ServiceProvider.GetRequiredService<HelloService>();

Console.WriteLine(ReferenceEquals(scoped1, scoped2)); // same scope
Console.WriteLine(ReferenceEquals(scoped1, anotherScope)); // different scopes
