using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Formidable;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public static class FormidableFormsHelper
    {
        public static IEnumerable<FormidableFieldModel> MapFormidableFields(JToken jtoken)
        {
            IEnumerable<FormidableFieldModel> response = Enumerable.Empty<FormidableFieldModel>();

            var fields = new List<FormidableFieldModel>();

            if(jtoken != null)
            {
                foreach(var result in jtoken)
                {
                    var values = result.FirstOrDefault();

                    var formidableFields = new FormidableFieldModel();

                    foreach (var item in ((JObject)values))
                    {

                        if (item.Key.ToLower() == "id")
                        {
                            formidableFields.Id = Convert.ToInt32(item.Value);
                        }

                        if (item.Key.ToLower() == "name")
                        {
                            formidableFields.Name = item.Value.ToString();
                        }

                        if (item.Key.ToLower() == "field_key")
                        {
                            formidableFields.FieldKey = item.Value.ToString();
                        }

                        if (item.Key.ToLower() == "type")
                        {
                            formidableFields.Type = item.Value.ToString();
                        }

                        if (item.Key.ToLower() == "default_value")
                        {
                            formidableFields.DefaultValue = item.Value.ToString();
                        }

                        if (item.Key.ToLower() == "field_order")
                        {
                            formidableFields.FieldOrder = Convert.ToInt32(item.Value);
                        }

                        if (item.Key.ToLower() == "required")
                        {
                            formidableFields.Required = Convert.ToInt32(item.Value);
                        }

                        if (item.Key.ToLower() == "form_id")
                        {
                            formidableFields.FormdId = Convert.ToInt32(item.Value);
                        }

                        if (formidableFields.Id.HasValue && !string.IsNullOrEmpty(formidableFields.Name) && formidableFields.FormdId.HasValue)
                        {
                            break;
                        }
                    }

                    fields.Add(formidableFields);
                }
            }

            if(fields.Any())
            {
                response = fields;
            }

            return response;
        }
    }
}
