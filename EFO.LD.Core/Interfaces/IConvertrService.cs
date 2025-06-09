using EFO.LD.Core.Dto;
using EFO.LD.Core.Models.ConvertrPublisher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IConvertrService
    {
        ConvertrPublisherFieldDto AddPublisherField(ConvertrPublisherFieldDto dto);
        ConvertrPublisherFieldDto GetPublisherFields(int campaignId, int formId);
        ConvertrPublisherFieldDto GetConvertrFields(int campaignId, int formId);
    }
}
