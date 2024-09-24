using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public class ProductPermissionHelper
    {
        public static string ToRole(string productName, string permissionAccessType)
        {
            return $"{productName.ToLower()}={permissionAccessType}";
        }
    }
}
