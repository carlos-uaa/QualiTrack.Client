global using DigitalPIR.Client;
global using DigitalPIR.Client.DataModels;
global using DigitalPIR.Client.Data_Models.PIR_Models;
global using DigitalPIR.Client.Services.DefectsCategoryService;
global using DigitalPIR.Client.Services.FaultyPartsService;
global using DigitalPIR.Client.Services.ModelsService;
global using DigitalPIR.Client.Services.PartsService;
global using DigitalPIR.Client.Services.PlantsService;
global using DigitalPIR.Client.Services.SupplierService;
global using DigitalPIR.Client.Services.CompaniesService;
global using DigitalPIR.Client.Services.UserService;
global using DigitalPIR.Client.Services.ContactGroupService;
global using DigitalPIR.Client.Services.NotificationsService;
global using DigitalPIR.Client.Services.PIRService;
global using DigitalPIR.Client.Services.AreaServices;
global using DigitalPIR.Client.Services.AreasFileService;
global using DigitalPIR.Client.Services.FileService;
global using DigitalPIR.Client.Services.AreasService;
global using DigitalPIR.Client.Services.LocationsService;
global using DigitalPIR.Client.Services.AlertTimeLimitsService;
global using DigitalPIR.Client.Services.NGTicketsService;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Blazored.LocalStorage;
using MudBlazor.Services;
using DigitalPIR.Client.Services.PartStatusService;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5223/") });
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://10.91.117.12:10203/") });

builder.Services.AddBlazoredLocalStorage();

builder.Services.AddMsalAuthentication(options =>
{
    builder.Configuration.Bind("AzureAd", options.ProviderOptions.Authentication);
    options.ProviderOptions.DefaultAccessTokenScopes
        .Add("https://graph.microsoft.com/User.Read");
});

builder.Services.AddMudServices();
builder.Services.AddScoped<IDefectsCategoryService, DefectsCategoryService>();
builder.Services.AddScoped<IFaultyPartsService, FaultyPartsService>();
builder.Services.AddScoped<IModelsService, ModelsService>();
builder.Services.AddScoped<IPartsService, PartsService>();
builder.Services.AddScoped<IPlantsService, PlantsService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IContactGroupService, ContactGroupService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAreasFileService, AreasFileService>();
builder.Services.AddScoped<IPIRService, PIRService>();
builder.Services.AddScoped<IAreaService, AreaService>();
builder.Services.AddScoped<IAreasFileService, AreasFileService>();
builder.Services.AddScoped<ILocationsService, LocationService>();
builder.Services.AddScoped<IPartStatusService, PartStatusService>();
builder.Services.AddScoped<INGTicketService, NGTicketService>();
builder.Services.AddScoped<IAlertTimeLimitService, AlertTimeLimitService>();

await builder.Build().RunAsync();

