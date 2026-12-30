// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormApi.BasePn.Infrastructure.Database.Base;

namespace Microting.eFormWorkflowBase.Infrastructure.Data.Entities
{
    public class AssignedSiteVersion : BaseEntity
    {
        public int SiteMicrotingUid { get; set; }
        public int? CaseMicrotingUid { get; set; }
    }
}
