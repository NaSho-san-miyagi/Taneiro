using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Windows;
using Taneiro.App.Navigation;
using Taneiro.App.Services;
using Taneiro.App.ViewModels;
using Taneiro.App.ViewModels.Dialogs;
using Taneiro.App.ViewModels.Pages;
using Taneiro.App.Views;
using Taneiro.Application.Repositories;
using Taneiro.Application.UseCases.Categories;
using Taneiro.Application.UseCases.StudySets;
using Taneiro.Infrastructure.Data;
using Taneiro.Infrastructure.Repositories;

namespace Taneiro.App;

public partial class App : System.Windows.Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                var databaseOptions = new DatabaseOptions
                {
                    DatabasePath = DatabasePathProvider.GetDefaultDatabasePath()
                };
                services.AddSingleton(databaseOptions);
                services.AddDbContextFactory<TaneiroDbContext>(options =>
                    options.UseSqlite(databaseOptions.ConnectionString));
                services.AddTransient<DatabaseInitializer>();

                services.AddSingleton<IStudySetRepository, StudySetRepository>();
                services.AddSingleton<ICategoryRepository, CategoryRepository>();

                services.AddTransient<CreateStudySetUseCase>();
                services.AddTransient<GetStudySetsUseCase>();
                services.AddTransient<GetStudySetByIdUseCase>();
                services.AddTransient<UpdateStudySetUseCase>();
                services.AddTransient<UpdateStudySetCategoryUseCase>();
                services.AddTransient<UpdateStudySetSettingsUseCase>();
                services.AddTransient<DeleteStudySetUseCase>();

                services.AddTransient<CreateCategoryUseCase>();
                services.AddTransient<GetCategoriesUseCase>();
                services.AddTransient<GetCategoryByIdUseCase>();
                services.AddTransient<UpdateCategoryUseCase>();
                services.AddTransient<DeleteCategoryUseCase>();

                services.AddTransient<CategoryManagerViewModel>();

                services.AddSingleton<INavigationService, NavigationService>();
                services.AddSingleton<IThemeService, ThemeService>();
                services.AddSingleton<IDialogService, DialogService>();
                services.AddSingleton<MainViewModel>();

                services.AddTransient<DashboardViewModel>();
                services.AddTransient<StudySetsViewModel>();
                services.AddTransient<ReviewViewModel>();
                services.AddTransient<AnalyticsViewModel>();
                services.AddTransient<DataManagementViewModel>();
                services.AddTransient<SettingsViewModel>();

                services.AddSingleton<MainWindow>();
            })
            .Build();

        await _host.StartAsync();

        try
        {
            var databaseInitializer = _host.Services.GetRequiredService<DatabaseInitializer>();
            await databaseInitializer.InitializeAsync();
        }
        catch (Exception ex)
        {
            var logger = _host.Services.GetRequiredService<ILogger<App>>();
            logger.LogCritical(ex, "データベースの初期化に失敗しました。");

            MessageBox.Show(
                "データベースの初期化に失敗したため、アプリケーションを起動できません。",
                "Taneiro - 起動エラー",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown(1);
            return;
        }

        var themeService = _host.Services.GetRequiredService<IThemeService>();
        themeService.SetTheme(Services.ThemeMode.Light);

        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        mainWindow.DataContext = _host.Services.GetRequiredService<MainViewModel>();

        mainWindow.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
        base.OnExit(e);
    }
}