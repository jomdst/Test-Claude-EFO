using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class PermissionModel : BaseTrackedModel
    {
        public string PermissionName { get; set; }
        public bool IsActive { get; set; }
        public long ProductId { get; set; }
    }

    public class ProductPermissionListModel
    {
        public long ProductId { get; set; }
        public string ProductName { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public IEnumerable<PermissionModel> Permissions { get; set; }
    }
}
