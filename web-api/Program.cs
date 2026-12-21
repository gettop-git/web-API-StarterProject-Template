using Microsoft.EntityFrameworkCore;
using NLog.Web;
using Repositories;
using Services;

using web_api;
using static System.Runtime.InteropServices.JavaScript.JSType;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IUserService, UserService>();
//builder.Services.AddDbContext<MyStorDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString(
//    "Data Source=srv2\\pupils;Initial Catalog=MyStorDB;Integrated Security=True;Trust Server Certificate=True")), ServiceLifetime.Transient);
builder.Services.AddDbContext<MyStorDBContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("school")));
builder.Services.AddTransient<IProductsRepository, ProductsRepository>();
builder.Services.AddTransient<IProductsService, ProductsService>();
builder.Services.AddTransient<ICategoriesRepository, CategoriesRepository>();
builder.Services.AddTransient<ICategoriesService, CategoriesService>();
builder.Services.AddTransient<IOrderRepository, OrderRepository>();
builder.Services.AddTransient<IOrderService, OrderService>();
builder.Services.AddTransient<IRatingRepository, RatingRepository>();
builder.Services.AddTransient<IRatingService, RatingService>();
builder.Services.AddOpenApi();
builder.Host.UseNLog();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
var app = builder.Build();


// Configure the HTTP request pipeline.

app.UseErrorHandlingMiddleware();

if (app.Environment.IsEnvironment("school")|| app.Environment.IsDevelopment()|| app.Environment.IsEnvironment("home"))
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}


app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapWhen(
    context => context.Request.Path.StartsWithSegments("/api"),
    apiApp =>
    {
        apiApp.UseRouting();
        apiApp.UseRatingMiddleware();
        apiApp.UseAuthorization();
        apiApp.UseEndpoints(endpoints => endpoints.MapControllers());
    });

app.MapControllers();

app.Run();
