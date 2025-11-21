using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SecurityCentral.Data.DbContext;
using SecurityCentral.Data.Repositories;
using SecurityCentral.Desktop.Components;
using SecurityCentral.Desktop.Forms;
using SecurityCentral.Desktop.Forms.Asset.Lists;
using SecurityCentral.Desktop.Forms.Control;
using SecurityCentral.Desktop.Forms.File;
using SecurityCentral.Desktop.Forms.RiskAnalysis;
using SecurityCentral.Desktop.Forms.RiskAnalysis.Lists;

namespace SecurityCentral.Desktop
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            // Vytvoøíme a nakonfigurujeme kontejner pro služby (Dependency Injection)
            IServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            IServiceProvider serviceProvider = services.BuildServiceProvider();

            // Použijeme service provider pro spuštìní migrace
            using (var scope = serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<SCdesktopDbContext>();

                // Spustíme migraci databáze
                dbContext.Database.Migrate();
            }


            ApplicationConfiguration.Initialize();
            var mainForm = serviceProvider.GetRequiredService<SCDesktop>();
            Application.Run(mainForm);
        }

        // Metoda pro konfiguraci služeb
        private static void ConfigureServices(IServiceCollection services)
        {
            // zaregistrujeme databázi
            services.AddDbContext<SCdesktopDbContext>(
                options => options.UseSqlite("Data Source=SCdesktop.db"));

            // Zde registrujeme další služby, jako jsou repozitáøe atd.
            services.AddScoped<IControlGroupRepository, ControlGroupRepository>();
            services.AddScoped<IControlRepository, ControlRepository>();
            services.AddScoped<IVulnerabilityRepository, VulnerabilityRepository>();
            services.AddScoped<IVulnerabilityTypeRepository, VulnerabilityTypeRepository>();
            services.AddScoped<IThreatRepository, ThreatRepository>();
            services.AddScoped<IThreatTypeRepository, ThreatTypeRepository>();
            services.AddScoped<IAssetGroupRepository, AssetGroupRepository>();
            services.AddScoped<IProbabilityRepository, ProbabilityRepository>();
            services.AddScoped<IRiskScenarioRepository, RiskScenarioRepository>();
            services.AddScoped<IScenarioControlRepository, ScenarioControlRepository>();
            services.AddScoped<ImportControls>();
            services.AddScoped<ImportProbabilities>();
            

            // Zaregistrujeme formuláøe
            services.AddSingleton<SCDesktop>(); // MainForm se bude vytváøet pouze jednou
            services.AddTransient<ControlGroupEdit>(); // Ostatní formuláøe budou nové instance
            services.AddTransient<ControlGroupList>();
            services.AddTransient<ControlEdit>();
            services.AddTransient<ControlList>();
            services.AddTransient<ThreatTypeList>();
            services.AddTransient<ThreatTypeEdit>();
            services.AddTransient<VulnTypeList>();
            services.AddTransient<VulnTypeEdit>();
            services.AddTransient<ThreatList>();
            services.AddTransient<ThreatEdit>();
            services.AddTransient<VulnList>();
            services.AddTransient<VulnEdit>();
            services.AddTransient<Import>();
            services.AddTransient<AssetGroupList>();
            services.AddTransient<AssetGroupEdit>();
            services.AddTransient<ProbabilityList>();
            services.AddTransient<ProbabilityEdit>();
            services.AddTransient<RiskScenarioEdit>();
            services.AddTransient<RiskScenarioList>();
            services.AddTransient<ScenarioControls>();
            services.AddTransient<RequiredControls>();

        }
    }
}