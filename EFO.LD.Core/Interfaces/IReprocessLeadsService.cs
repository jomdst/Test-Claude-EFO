using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IReprocessLeadsService
    {
        ReprocessLeadsModel AddReprocessLeads(ReprocessLeadsModel model);
    }
}
