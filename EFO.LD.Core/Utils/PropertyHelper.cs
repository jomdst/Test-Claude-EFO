using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public static class PropertyHelper
    {
        public  static void SetObjectProperty(string propertyName, string value, object obj)
        {
            PropertyInfo propertyInfo = obj.GetType().GetProperty(propertyName);
            // make sure object has the property we are after
            if (propertyInfo != null && propertyInfo.CanWrite)
            {
                propertyInfo.SetValue(obj, value, null);
            }
        }

        public static JObject GetObjectJson(object obj, int formId)
        {
            JObject jObj = new JObject();
            PropertyInfo[] props = obj.GetType().GetProperties();

            foreach (PropertyInfo prop in props)
            {
                var fieldName = prop.CustomAttributes.FirstOrDefault().NamedArguments.FirstOrDefault().TypedValue.Value.ToString().ToLower();
                
                if (fieldName != "form_id" && prop.GetValue(obj) != null)
                {
                    jObj.Add($"{formId}_{fieldName}", JToken.FromObject(prop.GetValue(obj)));
                }
                
                if(fieldName == "form_id")
                {
                    jObj.Add($"form_id", JToken.FromObject(prop.GetValue(obj)));
                }
            }

            return jObj;
        }
    }
}
