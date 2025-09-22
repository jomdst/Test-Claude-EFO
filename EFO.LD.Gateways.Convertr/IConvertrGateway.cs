using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Models.ConvertrPublisher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Gateways.Convertr
{
    public interface IConvertrGateway
    {
        Form? GetForm(int id);
        string? GetLeadFileTemplate(int campaignId, int formId);
        Dictionary<string, string> GenerateAuthHeaders(long expiresIn = 0, string token = null);
        Dictionary<string, string> GenerateAuthHeadersPublisher(long expiresIn = 0, string token = null);
        AuthModelLite GetCurrentSecretAccessToken();
        AuthModelLite GetCurrentPublisherSecretAccessToken();
        List<Form> GetFormByCid(int cid);
        List<PublisherFieldsModel> GetFields(int campaignId, int formId);
        PublisherResponse UploadLead(Dictionary<string, string> leadsToUpload, int campaignId, int formId, string email);
        List<LeadAutoUploadDto> GetLeadsAutoUpload(int campaignId);
    }
}
