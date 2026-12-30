// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microsoft.EntityFrameworkCore;
using Microting.eFormApi.BasePn.Abstractions;
using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;
using Microting.eFormDashboardBase.Infrastructure.Data.Entities;

namespace Microting.eFormDashboardBase.Infrastructure.Data
{
    public class eFormDashboardPnDbContext : DbContext, IPluginDbContext
    {
        public eFormDashboardPnDbContext() { }

        public eFormDashboardPnDbContext(DbContextOptions<eFormDashboardPnDbContext> options) : base(options)
        {
        }

        public DbSet<Dashboard> Dashboards { get; set; }
        public DbSet<DashboardVersion> DashboardVersions { get; set; }
        public DbSet<DashboardItem> DashboardItems { get; set; }
        public DbSet<DashboardItemVersion> DashboardItemVersions { get; set; }
        public DbSet<DashboardItemCompare> DashboardItemCompares { get; set; }
        public DbSet<DashboardItemCompareVersion> DashboardItemCompareVersions { get; set; }
        public DbSet<DashboardItemIgnoredFieldValue> DashboardItemIgnoredFieldValues { get; set; }
        public DbSet<DashboardItemIgnoredFieldValueVersion> DashboardItemIgnoredFieldValueVersions { get; set; }
        public DbSet<PluginConfigurationValue> PluginConfigurationValues { get; set; }
        public DbSet<PluginConfigurationValueVersion> PluginConfigurationValueVersions { get; set; }
        public DbSet<PluginPermission> PluginPermissions { get; set; }
        public DbSet<PluginGroupPermission> PluginGroupPermissions { get; set; }
        public DbSet<PluginGroupPermissionVersion> PluginGroupPermissionVersions { get; set; }
    }
}