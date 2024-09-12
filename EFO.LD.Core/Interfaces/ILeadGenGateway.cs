using EFO.LD.Core.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadGenGateway
    {
        ProspectoResponseModel SaveLead(string campaignId, string payload);
        List<LeadGenFieldsModel> GetProspectoFieldFormat(string campaignId);
        JObject ConstructLeadGenPayload(List<LeadGenFieldsModel> fields, AuditLogRequestModel requestModel);
    }
}
