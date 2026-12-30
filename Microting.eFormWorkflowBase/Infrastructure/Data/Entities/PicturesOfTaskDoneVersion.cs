// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eForm.Infrastructure.Data.Entities;

namespace Microting.eFormWorkflowBase.Infrastructure.Data.Entities
{
    public class PicturesOfTaskDoneVersion : BaseEntity
    {
        public string FileName { get; set; }
        public int WorkflowCaseId { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public int UploadedDataId { get; set; }
        public virtual WorkflowCase WorkflowCase { get; set; }
    }
}