using Microsoft.EntityFrameworkCore;
using SessionSurvival.Infrastructure.Data;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("SessionSurvival.WebApi")));

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SessionSurvival.Application.Common.Interfaces.IApplicationDbContext).Assembly));

builder.Services.AddScoped<SessionSurvival.Application.Common.Interfaces.IApplicationDbContext>(provider =>
    provider.GetRequiredService<SessionSurvival.Infrastructure.Data.ApplicationDbContext>());

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
