using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

/////

// Configure a chave secreta usada para assinar e verificar o token
var chaveSecreta = "QuackerPasser7903";
var chaveSimetrica = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(chaveSecreta));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "DuckEmissor", // emissor do token
            ValidAudience = "DuckReceptor", // público-alvo do token
            IssuerSigningKey = chaveSimetrica
        };
    });

/////


// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
