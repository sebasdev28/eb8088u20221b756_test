using System.Globalization;
using System.Reflection;
using AmericanAirlines.FleetManagement.u20221b756.Fleet.Application.EventHandlers;
using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Commands;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Queries;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Services;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Infrastructure.Services;
using AmericanAirlines.FleetManagement.u20221b756.Infrastructure.Persistence;
using AmericanAirlines.FleetManagement.u20221b756.Infrastructure.Persistence.Repositories;
using AmericanAirlines.FleetManagement.u20221b756.Interfaces.Localization;
using AmericanAirlines.FleetManagement.u20221b756.Interfaces.Middleware;
using AmericanAirlines.FleetManagement.u20221b756.Interfaces.Serialization;
using AmericanAirlines.FleetManagement.u20221b756.Interfaces.Transform;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Infrastructure.Persistence;
using Cortex.Mediator.DependencyInjection;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("AmericanAirlines")
    ?? throw new InvalidOperationException("ConnectionStrings:AmericanAirlines is required.");

builder.Services.AddDbContext<FleetManagementDbContext>(options =>
    options.UseMySQL(connectionString)
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            await FleetManagementDbContext.SeedAsync(
                (FleetManagementDbContext)context,
                cancellationToken);
        }));

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[]
    {
        new CultureInfo("en"),
        new CultureInfo("en-US"),
        new CultureInfo("es"),
        new CultureInfo("es-PE")
    };

    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.RequestCultureProviders =
    [
        new AcceptLanguageHeaderRequestCultureProvider()
    ];
});

builder.Services.AddControllers(options =>
    options.Filters.Add(new ProducesAttribute("application/json")))
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new FlightStatusJsonConverter());
        options.JsonSerializerOptions.Converters.Add(new UtcDateTimeJsonConverter());
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var localizer = context.HttpContext.RequestServices
            .GetRequiredService<Microsoft.Extensions.Localization.IStringLocalizer<ApiMessages>>();
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = localizer["ValidationError"],
            Detail = localizer["InvalidRequest"],
            Instance = context.HttpContext.Request.Path
        };
        return new BadRequestObjectResult(problem);
    };
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAircraftRepository, AircraftRepository>();
builder.Services.AddScoped<IFlightRepository, FlightRepository>();
builder.Services.AddScoped<IFleetContextFacade, FleetContextFacade>();
builder.Services.AddScoped<FlightDispatchedEventHandler>();
builder.Services.AddScoped<FlightAssembler>();
builder.Services.AddScoped<AircraftAssembler>();
builder.Services.AddCortexMediator([typeof(Program)]);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "American Airlines Fleet & Flight Operations API",
        Version = "v1",
        Description = "Fleet availability and pre-flight dispatch operations.",
        Contact = new OpenApiContact { Name = "Sebastian Becerra" }
    });
    options.MapType<EFlightStatus>(() => new OpenApiSchema
    {
        Type = "string",
        Enum =
        [
            new OpenApiString("SCHEDULED"),
            new OpenApiString("IN_FLIGHT"),
            new OpenApiString("COMPLETED"),
            new OpenApiString("CANCELLED")
        ]
    });
    options.MapType<DateTime>(() => new OpenApiSchema
    {
        Type = "string",
        Format = "date-time",
        Pattern = "^\\d{4}-\\d{2}-\\d{2} \\d{2}:\\d{2}:\\d{2}$"
    });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
});

var app = builder.Build();

app.UseRequestLocalization();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<FleetManagementDbContext>();
    await database.Database.EnsureCreatedAsync();
}

app.Run();
