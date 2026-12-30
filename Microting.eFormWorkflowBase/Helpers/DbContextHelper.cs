// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormWorkflowBase.Infrastructure.Data;
using Microting.eFormWorkflowBase.Infrastructure.Data.Factories;

namespace Microting.eFormWorkflowBase.Helpers
{
    public class DbContextHelper
    {
        private string ConnectionString { get; }

        public DbContextHelper(string connectionString)
        {
            ConnectionString = connectionString;
        }

        public WorkflowPnDbContext GetDbContext()
        {
            var contextFactory = new WorkflowPnContextFactory();

            return contextFactory.CreateDbContext(new[] { ConnectionString });
        }
    }
}
