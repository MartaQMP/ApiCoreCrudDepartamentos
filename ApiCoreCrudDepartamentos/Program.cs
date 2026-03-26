using ApiCoreCrudDepartamentos.Data;
using ApiCoreCrudDepartamentos.Repository;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddTransient<RepositoryDepartamento>();
string connection = builder.Configuration.GetConnectionString("SqlAzure");
builder.Services.AddDbContext<DepartamentoContext>(options => options.UseSqlServer(connection));
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", context =>
{
    context.Response.Redirect("/scalar");
    return Task.CompletedTask;
});
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
