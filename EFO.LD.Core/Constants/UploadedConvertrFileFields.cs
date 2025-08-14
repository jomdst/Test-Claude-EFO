using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Constants
{
    public class UploadedConvertrFileFields : IField
    {
        public const int Id = 1;
        public const int Filename = 2;
        public const int Label = 3;
        public const int Tag = 4;
        public const int CampaignId = 5;
        public const int FormId = 6;
        public const int Email = 7;
        public const int UploadedStatus = 8;
        public const int TotalLeadsCount = 9;
        public const int SuccessfulLeadsCount = 10;
        public const int SuccessfulLeadsFilename = 11;
        public const int FailedLeadsCount = 12;
        public const int FailedLeadsFilename = 13;
        public const int CreatedBy = 14;
        public const int CreatedOn = 15;

        public int[] All()
        {
            return new int[]
            {
                Id,
                Filename,
                Label,
                Tag,
                CampaignId,
                FormId,
                Email,
                UploadedStatus,
                TotalLeadsCount,
                SuccessfulLeadsCount,
                SuccessfulLeadsFilename,
                FailedLeadsCount,
                FailedLeadsFilename,
                CreatedBy,
                CreatedOn
            };

        }

        public int ObjectId()
        {
            return ObjectIds.UploadedConvertrFile;
        }

        public static string GetName(int id)
        {
            foreach(var field in typeof(UploadedConvertrFileFields).GetFields())
            {
                if ((int)field.GetValue(null) == id)
                    return field.Name;
            }

            return string.Empty;
        }

        public string GetFieldName(int fieldId)
        {
            switch (fieldId)
            {
                case Id: return "Id";
                case Filename: return "Filename";
                case Label: return "Label";
                case Tag: return "Tag";
                case CampaignId: return "CampaignId";
                case FormId: return "FormId";
                case Email: return "Email";
                case UploadedStatus: return "UploadedStatus";
                case TotalLeadsCount: return "TotalLeadsCount";
                case SuccessfulLeadsCount: return "SuccessfulLeadsCount";
                case SuccessfulLeadsFilename: return "SuccessfulLeadsFilename";
                case FailedLeadsCount: return "FailedLeadsCount";
                case FailedLeadsFilename: return "FailedLeadsFilename";
                case CreatedBy: return "CreatedBy";
                case CreatedOn: return "CreatedOn";

                default: return "Unknown";
            }
        }
    }
}
