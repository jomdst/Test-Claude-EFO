using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Constants
{
    public class GroupFields : IField
    {
        public const int Id = 1;
        public const int GroupName = 2;
        public const int IsActive = 3;
        public const int IsDeleted = 4;
        public const int CreatedOn = 5;
        public const int UpdatedOn = 6;

        public int ObjectId()
        {
            return ObjectIds.Group;
        }

        public int[] All()
        {
            return new int[]
            {
                Id,
                GroupName,
                IsActive,
                IsDeleted,
                CreatedOn,
                UpdatedOn
            };
        }

        public static string GetName(int id)
        {
            foreach (var field in typeof(GroupFields).GetFields())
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
                case Id: return "GroupId";
                case GroupName: return "GroupName";
                case IsActive: return "IsActive";
                case IsDeleted: return "IsDeleted";
                case CreatedOn: return "CreatedOn";
                case UpdatedOn: return "UpdatedOn";

                default: return "Unknown";
            }
        }
    }
}
