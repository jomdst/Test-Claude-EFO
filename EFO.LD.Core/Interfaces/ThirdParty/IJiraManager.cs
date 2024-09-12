using EFO.LD.Core.Models.ThirdParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces.ThirdParty  
{
    public interface IJiraManager
    {
        JiraCreateResponsetModel Create(Dictionary<string, string> formCollection);
    }
}
