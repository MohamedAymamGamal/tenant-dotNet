using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyApi.Interface;

namespace MyApi.data
{
    public class ApplicationDbContext : DbContext
    {
        public string? TenantId { get; set; }
        private readonly  ITenantService _tenantService;
        public ApplicationDbContext(DbContextOptions options, ITenantService tenantService): base(options)
        {
            _tenantService = tenantService;
            TenantId = _tenantService.GetTenant()?.TId;
        }
        public DbSet<Products> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Products>().HasQueryFilter(e => e.TenantId == TenantId);
            base.OnModelCreating(modelBuilder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var tenantConnectString = _tenantService.GetConnectionString();
            if (!string.IsNullOrEmpty(tenantConnectString))
            {
                var dbProvider = _tenantService.GetDatabaseProvider();
                if(dbProvider.ToLower() == "mssql")
                {
                    optionsBuilder.UseSqlServer(tenantConnectString);
                }
            }
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<IMustHaveTenant>().Where(e => e.State == EntityState.Added))
            {
                entry.Entity.TenantId = TenantId;
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}