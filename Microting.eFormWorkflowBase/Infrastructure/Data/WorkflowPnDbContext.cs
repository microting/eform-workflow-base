// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormWorkflowBase.Infrastructure.Data
{
    using eFormApi.BasePn.Abstractions;
    using eFormApi.BasePn.Infrastructure.Database.Entities;
    using Entities;
    using Microsoft.EntityFrameworkCore;

    public class WorkflowPnDbContext : DbContext, IPluginDbContext
    {
        public WorkflowPnDbContext() { }

        public WorkflowPnDbContext(DbContextOptions<WorkflowPnDbContext> options) : base(options)
        {
        }

        // Tables
        public DbSet<WorkflowCase> WorkflowCases { get; set; }


        // Version tables
        public DbSet<WorkflowCaseVersion> WorkflowCaseVersions { get; set; }


        // Common tables
        public DbSet<PluginConfigurationValue> PluginConfigurationValues { get; set; }

        public DbSet<PluginConfigurationValueVersion> PluginConfigurationValueVersions { get; set; }

        public DbSet<PluginPermission> PluginPermissions { get; set; }

        public DbSet<PluginGroupPermission> PluginGroupPermissions { get; set; }

        public DbSet<PluginGroupPermissionVersion> PluginGroupPermissionVersions { get; set; }

        public DbSet<AssignedSite> AssignedSites { get; set; }

        public DbSet<AssignedSiteVersion> AssignedSiteVersions { get; set; }

        public DbSet<PicturesOfTask> PicturesOfTasks { get; set; }

        public DbSet<PicturesOfTaskVersion> PicturesOfTasksVersions { get; set; }

        public DbSet<PicturesOfTaskDone> PicturesOfTaskDone { get; set; }

        public DbSet<PicturesOfTaskDoneVersion> PicturesOfTaskDoneVersions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

    }
}
