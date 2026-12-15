using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;

using CMaps.Data;
using CMaps.Data.Serveis;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<CMapsContext>();


builder.Services.AddScoped<LlocService>();
builder.Services.AddScoped<RessenyaService>();
builder.Services.AddScoped<ZonaService>();
builder.Services.AddScoped<UsuariService>();


builder.Services.AddControllers(options =>
{
    options.ModelMetadataDetailsProviders.Add( new SystemTextJsonValidationMetadataProvider());
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add( new JsonStringEnumConverter());
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
    });
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CMapsContext>();

    context.Database.EnsureCreated();
}


app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("frontend");
app.MapControllers();
app.Run();