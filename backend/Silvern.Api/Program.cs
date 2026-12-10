using DotNetEnv;
using Silvern.Api.ExceptionHandling;
using Silvern.Api.Extensions;
using Silvern.Api.Security;
using Silvern.Application;
using Silvern.Application.Interfaces.Security;
using Silvern.Infrastructure;
using Silvern.Infrastructure.Persistence;
using Silvern.Infrastructure.Persistence.Seed;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddAuthRateLimiting(builder.Configuration);
builder.Services.AddJwtAuthentication();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddApiControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSwaggerDocumentation();

var app = builder.Build();

app.UseExceptionHandler();
app.UseApiStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}

app.UseHttpsRedirection();
app.UseFrontendCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await DbInitializer.InitializeAsync(app.Services);

app.Run();
