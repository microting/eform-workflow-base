// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormWorkflowBase.Infrastructure.Const
{
    using System.Collections.Generic;

    public static class WorkflowCaseStatuses
    {
        public static List<KeyValuePair<string, int>> Statuses { get; }
            = new()
            {
                new("Ongoing", 0),
                new("Closed", 1),
                new("No status", 2),
                new ("Not initiated", 3),
                new ("Canceled", 4),
            };
    }
}
