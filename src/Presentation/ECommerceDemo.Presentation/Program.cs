using ECommerceDemo.Application.Abstraction.Authentication;
using ECommerceDemo.Application.Abstraction.UnitOfWork;
using ECommerceDemo.Application.Consumers;
using ECommerceDemo.Application.Options;
using ECommerceDemo.Application.Repositories.CartProducts;
using ECommerceDemo.Application.Repositories.Carts;
using ECommerceDemo.Application.Repositories.Categories;
using ECommerceDemo.Application.Repositories.Orders;
using ECommerceDemo.Application.Repositories.OrderStatuses;
using ECommerceDemo.Application.Repositories.Products;
using ECommerceDemo.Application.Repositories.ProductStocks;
using ECommerceDemo.Application.Repositories.Roles;
using ECommerceDemo.Application.Repositories.Warehouses;
using ECommerceDemo.Application.Services.Carts;
using ECommerceDemo.Application.Services.Categories;
using ECommerceDemo.Application.Services.Mails;
using ECommerceDemo.Application.Services.Orders;
using ECommerceDemo.Application.Services.Products;
using ECommerceDemo.Application.Services.Roles;
using ECommerceDemo.Application.Services.Warehouses;
using ECommerceDemo.Domain.Entites.Roles;
using ECommerceDemo.Domain.Entites.Users;
using ECommerceDemo.Infrastructure.Authentication;
using ECommerceDemo.Infrastructure.Services;
using ECommerceDemo.Persistence.Context;
using ECommerceDemo.Persistence.Repositories.CartProducts;
using ECommerceDemo.Persistence.Repositories.Carts;
using ECommerceDemo.Persistence.Repositories.Categories;
using ECommerceDemo.Persistence.Repositories.Orders;
using ECommerceDemo.Persistence.Repositories.OrderStatuses;
using ECommerceDemo.Persistence.Repositories.Products;
using ECommerceDemo.Persistence.Repositories.ProductStocks;
using ECommerceDemo.Persistence.Repositories.Roles;
using ECommerceDemo.Persistence.Repositories.Warehouses;
using ECommerceDemo.Persistence.Services.Carts;
using ECommerceDemo.Persistence.Services.Categories;
using ECommerceDemo.Persistence.Services.Orders;
using ECommerceDemo.Persistence.Services.Products;
using ECommerceDemo.Persistence.Services.Roles;
using ECommerceDemo.Persistence.Services.Warehouses;
using ECommerceDemo.Persistence.UnitOfWork;
using ECommerceDemo.Presentation.Middlewares;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<EcommerceDemoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"))
);

builder.Services.AddScoped<ICartProductRepository, CartProductRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IOrderStatusRepository, OrderStatusRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductStockRepository, ProductStockRepository>();
builder.Services.AddScoped<ICartProductRepository, CartProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IMailService, MailService>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IJwtProvider, JwtProvider>();

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<SmtpOptions>(
    builder.Configuration.GetSection("Smtp"));
builder.Services.Configure<RegisterEmailOptions>(
    builder.Configuration.GetSection("RegisterEmailOptions"));

builder.Services.AddIdentity<User, Role>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
    .AddEntityFrameworkStores<EcommerceDemoDbContext>()
    .AddDefaultTokenProviders();

var jwtSection = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSection["SecretKey"] ?? throw new InvalidOperationException("Jwt:Secret key not configured"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSection["Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.Name
    };
    options.SaveToken = true;
});

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "E Commerce API Demo", Version = "v1" });
    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter your valid token in the text input below.\r\n\r\nExample: 'eyJhbGci...'",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };
    c.AddSecurityDefinition("Bearer", securityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        { securityScheme, new[] { "Bearer" } }
    });
});

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<RegistrationEmailSenderConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        ushort customPort = 5672;

        cfg.Host("127.0.0.1", customPort, "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<ExceptionHandlerMiddleware>();

app.MapControllers();

app.Run();
