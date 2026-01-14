using HomeLibrary.Application;
using HomeLibrary.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// UI
builder.Services.AddControllersWithViews();

// ßÄÐÎ
builder.Services.AddInfrastructure();
builder.Services.AddApplication();

var app = builder.Build();


// pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

app.Run();
