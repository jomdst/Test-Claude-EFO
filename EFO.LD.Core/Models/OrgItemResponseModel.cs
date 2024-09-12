using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class OrganizationModel : BaseTrackedModel
    {
        public string OrgName { get; set; }
        public bool IsActive { get; set; }
        public bool IsPublic { get; set; }
    }

    public class OrgItemResponseModel : BaseResponseModel<OrgItemResponseDataModel>
    {
        public OrgItemResponseModel()
        {
            Data = new OrgItemResponseDataModel();
        }

    }
    public class OrgItemResponseDataModel
    {
        public OrganizationModel Items { get; set; }
        public bool Success { get; set; } = true;
    }
}
