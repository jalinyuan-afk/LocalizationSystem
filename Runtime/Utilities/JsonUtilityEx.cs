using UnityEngine;
using System;
using System.Collections.Generic;

namespace LocalizationSystem
{
    /// <summary>
    /// JSON序列化扩展工具（支持List和Dictionary）
    /// </summary>
    public class JsonUtilityEx
    {
        /// <summary>
        /// 序列化List为JSON
        /// </summary>
        public static string ToJson<T>(List<T> list)
        {
            Serialization<T> wrapper = new Serialization<T>(list);
            return JsonUtility.ToJson(wrapper);
        }

        /// <summary>
        /// 从JSON反序列化为List
        /// </summary>
        public static List<T> FromJson<T>(string json)
        {
            Serialization<T> wrapper = JsonUtility.FromJson<Serialization<T>>(json);
            return wrapper.ToList();
        }

        /// <summary>
        /// 从JSON反序列化为List（用于外部生成的JSON）
        /// </summary>
        public static List<T> FromJsonLegacy<T>(string json)
        {
            Serialization<T> wrapper = JsonUtility.FromJson<Serialization<T>>("{\"target\":" + json + "}");
            return wrapper.ToList();
        }

        /// <summary>
        /// 序列化Dictionary为JSON
        /// </summary>
        public static string ToJson<TKey, TValue>(Dictionary<TKey, TValue> dic)
        {
            Serialization<TKey, TValue> wrapper = new Serialization<TKey, TValue>(dic);
            return JsonUtility.ToJson(wrapper);
        }

        /// <summary>
        /// 从JSON反序列化为Dictionary
        /// </summary>
        public static Dictionary<TKey, TValue> FromJson<TKey, TValue>(string json)
        {
            Serialization<TKey, TValue> wrapper = JsonUtility.FromJson<Serialization<TKey, TValue>>(json);
            return wrapper.ToDictionary();
        }

        /// <summary>
        /// List序列化包装类
        /// </summary>
        [Serializable]
        private class Serialization<T>
        {
            public List<T> target;

            public Serialization(List<T> target)
            {
                this.target = target;
            }

            public List<T> ToList()
            {
                return target;
            }
        }

        /// <summary>
        /// Dictionary序列化包装类
        /// </summary>
        [Serializable]
        private class Serialization<TKey, TValue>
        {
            public List<TKey> keys;
            public List<TValue> values;

            public Serialization(Dictionary<TKey, TValue> dictionary)
            {
                keys = new List<TKey>(dictionary.Keys);
                values = new List<TValue>(dictionary.Values);
            }

            public Dictionary<TKey, TValue> ToDictionary()
            {
                var dictionary = new Dictionary<TKey, TValue>();
                for (int i = 0; i < keys.Count; i++)
                {
                    dictionary.Add(keys[i], values[i]);
                }
                return dictionary;
            }
        }
    }
}
