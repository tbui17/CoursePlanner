using CommunityToolkit.Maui;
using CoursePlanner.Pages;
using CoursePlanner.Services;
using CoursePlanner.Utils;
using Lib;
using Lib.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using ViewModels.Interfaces;
using ViewModels.PageViewModels;
using ViewModels.Services;

namespace CoursePlanner;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
           .UseMauiApp<App>()
           .UseMauiCommunityToolkit()
           .UseLocalNotification()
           .ConfigureFonts
            (
                fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                }
            );


        Configs
           .ConfigBackendServices(builder.Services)
           .AddDbContext<LocalDbCtx>(x => x
                   .UseSqlite($"DataSource={FileSystem.Current.AppDataDirectory}/database.db")
                   .EnableSensitiveDataLogging()
                   .EnableDetailedErrors()
                   .LogTo(Console.WriteLine),
                ServiceLifetime.Transient
            )
           .AddDbContextFactory<LocalDbCtx>(lifetime: ServiceLifetime.Transient)
           .AddSingleton<INavigationService, AppService>()
           .AddSingleton<IAppService, AppService>()
           .AddSingleton<ILocalNotificationService, LocalNotificationService>()
           .AddTransientRefresh<MainPage, MainViewModel>()
           .AddTransientRefresh<DetailedTermPage, DetailedTermViewModel>()
           .AddTransientRefresh<EditTermPage, EditTermViewModel>()
           .AddTransientRefresh<DetailedCoursePage, DetailedCourseViewModel>()
           .AddTransientRefresh<EditCoursePage, EditCourseViewModel>()
           .AddTransientRefresh<InstructorFormPage, InstructorFormViewModel>()
           .AddTransientRefresh<EditNotePage, EditNoteViewModel>()
           .AddTransientRefresh<EditAssessmentPage, EditAssessmentViewModel>()
           .AddTransient<DevPage>()
           .AddTransient<DbSetup>();

        builder.Logging.AddConsole();

#if DEBUG
        builder
           .Logging
           .AddDebug();
#endif


        var app = builder.Build();

        app
           .Services
           .GetRequiredService<DbSetup>()
           .SetupDb();


        return app;
    }
}

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTransientRefresh<TPage, TViewModel>(this IServiceCollection services)
        where TPage : Page, IRefreshablePage<TViewModel>
        where TViewModel : class, IRefreshable

    {
        services.AddTransient<TViewModel>();
        services.AddTransient<TPage>(x =>
        {
            var page = x.Activate<TPage>();
            page.Appearing += async (_, _) => await page.Model.RefreshAsync();
            return page;
        });
        return services;
    }


    public static T Activate<T>(this IServiceProvider provider)
    {
        return ActivatorUtilities.CreateInstance<T>(provider);
    }
}