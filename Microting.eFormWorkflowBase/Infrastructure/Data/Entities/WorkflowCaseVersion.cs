// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormWorkflowBase.Infrastructure.Data.Entities
{
    using System;

    public class WorkflowCaseVersion : PnBase
    {
        public int WorkflowCaseId { get; set; }

        public string Description { get; set; }

        public DateTime DateOfIncident { get; set; }

        public int? CreatedBySiteId { get; set; }

        public string CreatedBySiteName { get; set; }

        public string IncidentType { get; set; }

        public int IncidentTypeId { get; set; }

        public string IncidentPlace { get; set; }

        public int IncidentPlaceId { get; set; }

        public DateTime? Deadline { get; set; }

        public string ActionPlan { get; set; }

        public string SolvedBy { get; set; }

        public string Status { get; set; }

        public bool PhotosExist { get; set; }

        public int? NumberOfPhotos { get; set; }

        public int MicrotingId { get; set; }

        public int CheckMicrotingUid { get; set; }

        public int CheckId { get; set; }

        public int? DeployedMicrotingUid { get; set; }
    }
}
