using frontend.mvc.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<WorkflowApiClient>(client =>
{
    var baseUrl = builder.Configuration["ServiceUrls:WorkflowApi"] ?? "http://localhost:5083";
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services.AddHttpClient<UserManagementApiClient>(client =>
{
    var baseUrl = builder.Configuration["ServiceUrls:UserManagementApi"] ?? "http://localhost:5271";
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
