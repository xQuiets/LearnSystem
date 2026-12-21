using LearnSystem.Components;
using LearnSystem.Services;
using LearnSystem.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<DisciplineService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<RegisterService>();
builder.Services.AddScoped<ProgressService>();

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseMySql("Server=MySQL-8.0;Port=3306;Database=LearnEmployes;User=root;Password=;SslMode=None;",
    ServerVersion.AutoDetect("Server=MySQL-8.0;Port=3306;Database=LearnEmployes;User=root;Password=;SslMode=None;")));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

Console.WriteLine(builder.Configuration.GetConnectionString("DefaultConnection"));