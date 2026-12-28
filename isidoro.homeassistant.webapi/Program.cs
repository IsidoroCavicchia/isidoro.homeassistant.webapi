using isidoro.homeassistant.application.Configuration;
using isidoro.homeassistant.data.Configurations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
	.AddApplication()
	.AddData(builder.Configuration);

// Tokens émis par isidoro.secureapi (OpenIddict) : validation de la signature via sa clé publique (JWKS)
builder.Services
	.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.Authority = builder.Configuration["SecureApi:Authority"];
		options.MapInboundClaims = false;
		options.TokenValidationParameters.ValidateAudience = false;
		options.TokenValidationParameters.NameClaimType = "name";
	});

builder.Services.AddAuthorizationBuilder()
	.SetFallbackPolicy(new AuthorizationPolicyBuilder()
		.RequireAuthenticatedUser()
		.Build());

var app = builder.Build();

app.UseForwardedHeaders();

app.UseCors(policyBuilder =>
{
	policyBuilder
		.WithOrigins(builder.Configuration.GetValue<string>("WebClient:Url")!)
		.AllowAnyMethod()
		.AllowAnyHeader()
		.AllowCredentials();
});

// Configure the HTTP request pipeline.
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
