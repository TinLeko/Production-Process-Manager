using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PPM.Desktop.Api;
using PPM.Desktop.Services;
using PPM.Desktop.Services.Interfaces;
using PPM.Desktop.ViewModels;
using PPM.Desktop.Views;
using Refit;

namespace PPM.Desktop.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddCommonServices(this IServiceCollection collection,
        IConfiguration configuration, Func<Window?> mainWindowAccessor)
        {
            var baseUrl = configuration["Api:BaseUrl"] ?? "http://localhost:5235";

            collection.AddSingleton<ISessionService, SessionService>();
            collection.AddSingleton<INavigationService, NavigationService>();
            collection.AddSingleton<IDialogService>( sp =>
                {
                    var service = new DialogService(mainWindowAccessor);
                    return service;
                });
            
            collection.AddTransient<AuthenticationHeaderHandler>();
            collection.AddRefitClient<IPPMAPI>(new RefitSettings
            {
                ContentSerializer = new SystemTextJsonContentSerializer(new JsonSerializerOptions(JsonSerializerDefaults.Web))
            }).ConfigureHttpClient(client =>
            {
                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            }).AddHttpMessageHandler<AuthenticationHeaderHandler>();

            collection.AddSingleton<MainWindowViewModel>();
            collection.AddTransient<LoginViewModel>();
            collection.AddTransient<AdminViewModel>();
            collection.AddTransient<WorkPositionsViewModel>();
            collection.AddTransient<UsersViewModel>();
            collection.AddTransient<WorkPositionEditorViewModel>();
            collection.AddTransient<UserWorkstationViewModel>();

            return collection;
        }
    }
}