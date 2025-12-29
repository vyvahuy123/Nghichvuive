using Microsoft.EntityFrameworkCore;
using BE.Data;
using BE.Service.Categorys;
using BE.Service.InvoiceDetails;
using BE.Service.Invoices;
using BE.Service.Products;
using BE.Service.Suppliers;
using BE.Service.UserRoles;
using BE.Service.Users;
using BE.SeedData;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controllers + JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI các service
builder.Services.AddTransient<IProductService, ProductService>();
builder.Services.AddTransient<ICategoryService, CategoryService>();
builder.Services.AddTransient<IUserRoleService, UserRoleService>();
builder.Services.AddTransient<ISupplierService, SupplierService>();
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<IInvoiceDetailService, InvoiceDetailService>();
builder.Services.AddTransient<IInvoiceService, InvoiceService>();

// ⚠️ THÊM CORS Ở ĐÂY ĐỂ REACT GỌI ĐƯỢC API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000")   // Port mặc định của React
              .AllowAnyHeader()
              .AllowAnyMethod();
        // Nếu sau này dùng cookie/auth thì thêm: .AllowCredentials();
    });
});
var app = builder.Build();

// ⚠️ ĐẶT CORS ĐẦU TIÊN TRONG PIPELINE
app.UseCors("AllowReactApp");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ⚠️ ĐẶT UseHttpsRedirection SAU CORS
//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();