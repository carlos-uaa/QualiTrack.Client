global using DigitalPIR.Client;
global using DigitalPIR.Client.DataModels;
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
global using DigitalPIR.Client.Services.LoginService;
global using DigitalPIR.Client.Services.SortReportsService;
global using DigitalPIR.Client.Services.GroupsService;
global using DigitalPIR.Client.Services.ReporterService;
global using DigitalPIR.Client.Services.ExternalFileService;
global using DigitalPIR.Client.Services.ResourceService;
global using DigitalPIR.Client.Services.SharedServices.LoadingDialogService;
global using DigitalPIR.Client.Infrastructure;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Blazored.LocalStorage;
using MudBlazor.Services;
using DigitalPIR.Client.Services.PartStatusService;
using Microsoft.AspNetCore.Http.Features;
using System.Linq;
using System.Text.Json;
using DigitalPIR.Client.Data_Models;
using static System.Net.WebRequestMethods;
using Microsoft.Extensions.DependencyInjection;
using DigitalPIR.Client.Services.ProgressService;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

//Dev
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7225/"), Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite) });

//Testing
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://10.91.117.12:10204/"), Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite) });

//Prod
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://10.91.117.12:10203/"), Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite) });

//Proveedores
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://ec2amaz-s74pd8m.compas-mexico.com:10017/"), Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite) });
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:10017/"), Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite) });

var http = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
var stream = await http.GetStreamAsync("appsettings.json");

var config = new ConfigurationBuilder()
    .AddJsonStream(stream)
    .Build();

builder.Configuration.AddConfiguration(config); // esto extiende el actual

// Puedes leer tus valores as�:
var apiBaseUrl = builder.Configuration.GetValue<string>("Environment:ExternalApiBaseUrl");

// Registrar HttpClient con la URL base
builder.Services.AddScoped(sp => new HttpClient
{  
    BaseAddress = new Uri(apiBaseUrl!),
    Timeout = Timeout.InfiniteTimeSpan
});

builder.Services.AddSingleton<BLOBConnect>();

builder.Services.AddBlazoredLocalStorage();

builder.Services.Configure<FormOptions>(options => {
    options.MultipartBodyLengthLimit = 100 * 1024 * 1024; 
});

builder.Services.AddMsalAuthentication(options =>
{
    builder.Configuration.Bind("AzureAd", options.ProviderOptions.Authentication);
    options.ProviderOptions.DefaultAccessTokenScopes
        .Add("https://graph.microsoft.com/User.Read");
    //options.ProviderOptions.LoginMode = "redirect";
});

builder.Services.AddMudServices(config =>
    {
        config.SnackbarConfiguration.HideTransitionDuration = 10;
    }
);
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
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ISortReportsService, SortReportsService>();
builder.Services.AddScoped<IGroupsService, GroupService>();
builder.Services.AddScoped<IReporterService, ReporterService>();
builder.Services.AddScoped<ILoadingDialogService, LoadingDialogService>();
builder.Services.AddScoped<IExternalFileService, ExternalFileService>();
builder.Services.AddScoped<IResourceService, ResourceService>();

builder.Services.AddSingleton<ProgressService>();

await builder.Build().RunAsync();

