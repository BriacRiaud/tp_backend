using ApiEnCouches.DataAccess;
using ApiEnCouches.DataAccess.DataAccess;
using ApiEnCouches.DataAccess.IDataAccess;
using ApiEnCouches.DataAccess.Seed;

using ApiEnCouches.Service.IService;
using ApiEnCouches.Service.Service;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IArticleService, ArticleService>();
builder.Services.AddScoped<IArticleDataAccess, ArticleDataAccess>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserDataAccess, UserDataAccess>();

builder.Services.AddScoped<ISalleService, SalleService>();
builder.Services.AddScoped<ISalleDataAccess, SalleDataAccess>();

builder.Services.AddScoped<ISlotService, SlotService>();
builder.Services.AddScoped<ISlotDataAccess, SlotDataAccess>();

builder.Services.AddScoped<ISeeder, ArticleSeeder>();
builder.Services.AddScoped<ISeeder, UserSeeder>();
builder.Services.AddScoped<ISeeder, SalleSeeder>();
builder.Services.AddScoped<ISeeder, SlotSeeder>();

builder.Services.AddScoped<DbSeeder>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString)
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();

    db.Database.Migrate();
    await seeder.Execute(db, app.Environment.IsProduction());
}

app.UseAuthorization();
app.MapControllers();
app.Run();
