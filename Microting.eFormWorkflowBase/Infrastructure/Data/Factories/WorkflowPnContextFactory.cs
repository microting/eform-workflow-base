// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormWorkflowBase.Infrastructure.Data.Factories
{
    using System;
    using System.Linq;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    public class WorkflowPnContextFactory : IDesignTimeDbContextFactory<WorkflowPnDbContext>
    {
        public WorkflowPnDbContext CreateDbContext(string[] args)
        {
            const string defaultCs = "Server=localhost;port=3306;Database=workflow-pn;user=root;password=secretpassword;Convert Zero Datetime=true;";
            var optionsBuilder = new DbContextOptionsBuilder<WorkflowPnDbContext>();

            optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
                ServerVersion.AutoDetect(args.Any() ? args[0] : defaultCs)), mySqlOptionsAction: builder =>
            {
                builder.EnableRetryOnFailure();
            });

            return new WorkflowPnDbContext(optionsBuilder.Options);
            // dotnet ef migrations add InitialCreate --project Microting.eFormWorkflowBase --startup-project DBMigrator
        }
    }
}