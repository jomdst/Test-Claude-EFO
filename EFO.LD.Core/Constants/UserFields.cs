using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Constants
{
    public class UserFields : IField
    {
        public const int Id = 1;
        public const int FirstName = 2;
        public const int LastName = 3;
        public const int Email = 4;
        public const int ProviderType = 5;
        public const int ProviderTypeName = 6;
        public const int MobileNumber = 7;
        public const int IsPasswordResetRequired = 8;
        public const int IsActive = 9;
        public const int IsLocked = 10;
        public const int IsDeleted = 11;
        public const int CreatedOn = 12;
        public const int UpdatedOn = 13;

        public int ObjectId()
        {
            return ObjectIds.User;
        }

        //public class ObjectIds
        //{
        //    public const int User = 1;
        //}

        public int[] All()
        {
            return new int[]
            {
                Id,
                FirstName,
                LastName,
                Email,
                ProviderType,
                ProviderTypeName,
                MobileNumber,
                IsPasswordResetRequired,
                IsActive,
                IsLocked,
                IsDeleted,
                CreatedOn,
                UpdatedOn
            };
        }

        public static string GetName(int id)
        {
            foreach (var field in typeof(UserFields).GetFields())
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
                case Id: return "UserId";
                case FirstName: return "FirstName";
                case LastName: return "LastName";
                case Email: return "Email";
                case ProviderType: return "ProviderType";
                case ProviderTypeName: return "ProviderTypeName";
                case MobileNumber: return "MobileNumber";
                case IsPasswordResetRequired: return "IsPasswordResetRequired";
                case IsActive: return "IsActive";
                case IsLocked: return "IsLocked";
                case IsDeleted: return "IsDeleted";
                case CreatedOn: return "CreatedOn";
                case UpdatedOn: return "UpdatedOn";

                default: return "Unknown";
            }
        }
    }
}
