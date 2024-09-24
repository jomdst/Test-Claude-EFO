using Amazon.DynamoDBv2.Model;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace EFO.LD.Repositories.DynamoDB
{
    public static class DynamoDBExtensions
    {

        static Type LONG_DATA_TYPE = typeof(long);
        static Type INT_DATA_TYPE = typeof(int);
        static Type FLOAT_DATA_TYPE = typeof(float);
        static Type DOUBLE_DATA_TYPE = typeof(double);
        static Type DECIMAL_DATA_TYPE = typeof(decimal);
        static Type STRING_DATA_TYPE = typeof(string);
        static Type BOOLEAN_DATA_TYPE = typeof(bool);
        static Type DATETIME_DATA_TYPE = typeof(DateTime);

        public static AttributeValue AsAttributeValue(this string val)
        {
            return new AttributeValue() { S = string.IsNullOrEmpty(val) ? string.Empty : val.ToString() };
        }

        public static AttributeValue AsAttributeValue(this sbyte? val)
        {
            return new AttributeValue() { N = val == null ? "0" : val.ToString() };
        }

        public static AttributeValue AsAttributeValue(this int val)
        {
            return new AttributeValue() { N = val.ToString() };
        }

        public static AttributeValue AsAttributeValue(this long val)
        {
            return new AttributeValue() { N = val.ToString() };
        }

        public static AttributeValue AsAttributeValue(this float val)
        {
            return new AttributeValue() { N = val.ToString() };
        }

        public static AttributeValue AsAttributeValue(this double val)
        {
            return new AttributeValue() { N = val.ToString() };
        }

        public static AttributeValue AsAttributeValue(this decimal? val)
        {
            return new AttributeValue() { N = val == null ? "0" : val.ToString() };
        }

        public static AttributeValue AsAttributeValue(this decimal val)
        {
            return new AttributeValue() { N = val.ToString() };
        }

        public static AttributeValue AsAttributeValue(this bool val)
        {
            return new AttributeValue() { BOOL = val };
        }

        public static AttributeValue AsAttributeValue(this DateTime val)
        {
            return new AttributeValue() { S = val.ToDBSafeString() };
        }

        public static T SafeGetValue<T>(this Dictionary<string, AttributeValue> item, string attributeName)
        {
            T xVal = default;
            Type typ = typeof(T);

            try
            {
                if (item.ContainsKey(attributeName))
                {
                    if (typ == STRING_DATA_TYPE)
                    {
                        xVal = (T)Convert.ChangeType(item[attributeName].S, typ, CultureInfo.InvariantCulture);
                    }
                    else if (typ == INT_DATA_TYPE || typ == LONG_DATA_TYPE || typ == FLOAT_DATA_TYPE || typ == DOUBLE_DATA_TYPE || typ == DECIMAL_DATA_TYPE)
                    {
                        xVal = (T)Convert.ChangeType(item[attributeName].N, typ, CultureInfo.InvariantCulture);
                    }
                    else if (typ == BOOLEAN_DATA_TYPE)
                    {
                        xVal = (T)Convert.ChangeType(item[attributeName].BOOL, typ, CultureInfo.InvariantCulture);
                    }
                    else if (typ == DATETIME_DATA_TYPE)
                    {
                        string dateTimeValue = item[attributeName].S;
                        DateTime dVal = DateTime.MinValue;
                        if (!string.IsNullOrWhiteSpace(dateTimeValue))
                        {
                            // use boxing for compilation error
                            dVal = DateTime.ParseExact(dateTimeValue, ISO_8601_FORMAT, CultureInfo.InvariantCulture);
                            xVal = (T)Convert.ChangeType(dVal, typ, CultureInfo.InvariantCulture);
                        }
                    }
                }
            }
            catch
            {
                // return default vaue
            }


            return xVal;
        }

        const string ISO_8601_FORMAT = "s";

        public static string ToDBSafeString(this DateTime dateTime)
        {
            return dateTime.ToString(ISO_8601_FORMAT);
        }
    }
}
