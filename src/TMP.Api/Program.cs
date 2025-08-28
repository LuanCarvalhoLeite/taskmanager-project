using TMP.Api.Config;
using TMP.Infrastructure;
using TMP.Application;
using TMP.Api.FIlter;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerConfig();

//Infra
builder.Services.AddInfra(builder.Configuration);

//Application
builder.Services.AddApplication();

//Jwt
builder.Services.AddJwtConfig(builder.Configuration);

//Filter
builder.Services.AddMvc(options => options.Filters.Add(typeof(ExceptionFilter)));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
