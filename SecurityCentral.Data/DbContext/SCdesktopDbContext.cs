using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SecurityCentral.Data.Entities;

namespace SecurityCentral.Data.DbContext
{
    public class SCdesktopDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbSet<ControlGroup> ControlGroups { get; set; }
        public DbSet<Control> Controls { get; set; }
        public DbSet<ThreatType> ThreatTypes { get; set; }
        public DbSet<Threat> Threats { get; set; }
        public DbSet<Vulnerability> Vulnerabilities { get; set; }
        public DbSet<VulnerabilityType> VulnerabilityTypes { get; set; }
        public DbSet<AssetGroup> AssetGroups { get; set; }
        public DbSet<Probability> Probabilities { get; set; }
        public DbSet<RiskScenario> RiskScenarios { get; set; }
        public DbSet<ScenarioControl> ScenarioControls { get; set; }


        // 1. Konstruktor pro nástroje dotnet ef (musí zůstat!)
        public SCdesktopDbContext() { }

        // 2. Konstruktor pro Dependency Injection
        public SCdesktopDbContext(DbContextOptions<SCdesktopDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite("Data Source=SCdesktop.db");
        }

    }
}
