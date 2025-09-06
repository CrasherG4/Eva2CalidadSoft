using RazasPerrosApp.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("PerrosApi", client =>
{
    client.BaseAddress = new Uri("https://dogapi.dog/api/v2/");
});

builder.Services.AddScoped<ClientePerrosApi>();

var app = builder.Build();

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
    pattern: "{controller=Razas}/{action=Indice}/{id?}");

app.Run();
