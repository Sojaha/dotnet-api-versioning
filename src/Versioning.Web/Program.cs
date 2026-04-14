using QsV1 = Versioning.QueryString.Client.V1;
using QsV2 = Versioning.QueryString.Client.V2;
using UrlV1 = Versioning.UrlSegment.Client.V1;
using UrlV2 = Versioning.UrlSegment.Client.V2;
using Versioning.Web.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddServiceDiscovery();

// Named HttpClient pointing at the gateway — shared by all generated clients.
builder.Services
    .AddHttpClient("gateway", client =>
        client.BaseAddress = new Uri("https+http://versioning-gateway/"))
    .AddServiceDiscovery();

// QueryString API — NSwag-generated typed clients from Versioning.QueryString.Client.
builder.Services.AddScoped<QsV1.IProductsClient>(sp =>
    new QsV1.ProductsClient("", sp.GetRequiredService<IHttpClientFactory>().CreateClient("gateway")));

builder.Services.AddScoped<QsV2.IProductsClient>(sp =>
    new QsV2.ProductsClient("", sp.GetRequiredService<IHttpClientFactory>().CreateClient("gateway")));

// UrlSegment API — NSwag-generated typed clients from Versioning.UrlSegment.Client.
builder.Services.AddScoped<UrlV1.IProductsClient>(sp =>
    new UrlV1.ProductsClient("", sp.GetRequiredService<IHttpClientFactory>().CreateClient("gateway")));

builder.Services.AddScoped<UrlV2.IProductsClient>(sp =>
    new UrlV2.ProductsClient("", sp.GetRequiredService<IHttpClientFactory>().CreateClient("gateway")));

var app = builder.Build();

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
