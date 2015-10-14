

using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Serialization;

namespace Aims.Serializer
{
    using System;
    using System.Text;

    using Newtonsoft.Json;

    public class JsonNetSerializer : ISerializer
    {
        protected readonly JsonSerializerSettings _settings;

        public JsonNetSerializer(JsonSerializerSettings settings = null)
        {
            this._settings = settings ?? new JsonSerializerSettings();
        }

        public object Deserialize(byte[] value, Type objectType)
        {
            return JsonConvert.DeserializeObject(Encoding.UTF8.GetString(value), objectType, this._settings);
        }

        public byte[] Serialize(object value)
        {
            return Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(value, this._settings));
        }
    }
}