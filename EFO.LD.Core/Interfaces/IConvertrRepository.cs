using EFO.LD.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IConvertrRepository
    {
        ConvertrPublisherFieldDto AddPublisherField(ConvertrPublisherFieldDto dto);
        ConvertrPublisherFieldDto GetPublisherFields(int campaignId, int formId);
    }
}
