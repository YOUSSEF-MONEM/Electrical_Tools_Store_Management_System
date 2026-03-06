using Electrical_Tools_Store_Management_System.Core;
using Electrical_Tools_Store_Management_System.EF;
using Electrical_Tools_Store_Management_System.EF.Repository;
using ElectricalToolsStore.Application.InterfacesToExternalServices;
using ElectricalToolsStore.Application.InterfacesServices;
using ElectricalToolsStore.Infrastructure.ExternalServices;
using ElectricalToolsStore.Application.Services;
using ElectricalToolsStore.Middlewares;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ElectricalToolsStore.MappingConfiguration;
using ElectricalToolsStore.Core.Interfaces;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>();
//builder.Services.AddSingleton(jwtOptions!);
// Options Pattern
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt"));

var jwtSection = builder.Configuration.GetSection("Jwt");
var signingKey = jwtSection["SigningKey"];

builder.Services.AddAuthentication(options =>
{
options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme,
    options =>
    {
         options.SaveToken = true;
         
         options.TokenValidationParameters = new TokenValidationParameters
         {
             ValidateIssuer = true,
             ValidIssuer = jwtSection["Issuer"],
         
             ValidateAudience = true,
             ValidAudience = jwtSection["Audience"],

             ValidateIssuerSigningKey = true,
             IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey!)),

             ValidateLifetime = true,
             ClockSkew = TimeSpan.Zero //ده يعني بمجرد ما التوكن تخلص هتخلص بالظبط مش هيبقى في وقت زيادة
         };
    });


builder.Services.AddDbContext<ElectricalToolsStoreDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IAuthServicecs, AuthService>();
builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductImageService, ProductImageService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();
app.UseStaticFiles();

app.UseAuthentication();  // أولاً: يفك الـ JWT ويعبي User.Identity

app.UseActiveUserCheck();  // ثانياً: بعده عشان User.Identity يكون جاهز

app.UseAuthorization(); // ثالثاً: Roles



app.MapControllers();

app.Run();
