using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Common
{
    public class DataReflectionHelper
    {
        /// <summary>
        /// 反射填充数据
        /// </summary>
        /// <param name="dr"></param>
        /// <param name="dt"></param>
        public static T ReflectFillingData<T>(DataRow dr, DataTable dt)
            where T : class, new()
        {
            Type t = typeof(T);
            T obj = new T();
            foreach (var item in t.GetProperties())
            {
                if (!dt.Columns.Contains(item.Name))
                {
                    continue;
                }
                string value = dr[item.Name].ToString();
                //判断是否泛型类型
                if (!item.PropertyType.IsGenericType)
                {
                    item.SetValue(obj, string.IsNullOrEmpty(value) ? null : Convert.ChangeType(value, item.PropertyType), null);
                }
                else
                {
                    Type genericTypeDefinition = item.PropertyType.GetGenericTypeDefinition();
                    if (genericTypeDefinition == typeof(Nullable<>))
                    {
                        item.SetValue(obj, string.IsNullOrEmpty(value) ? null : Convert.ChangeType(value, Nullable.GetUnderlyingType(item.PropertyType)), null);
                    }
                }
            }
            return obj;
        }

        /// <summary>
        /// 反射填充数据
        /// </summary>
        /// <param name="dr"></param>
        /// <param name="dt"></param>
        public static T ReflectFillingData_Obj<T>(T model)
            where T : class, new()
        {
            Type t = model.GetType();
            T obj = new T();
            foreach (var item in t.GetProperties())
            {

                //判断是否泛型类型
                if (!item.PropertyType.IsGenericType)
                {
                    item.SetValue(obj, item.GetValue(model) == null ? null : Convert.ChangeType(item.GetValue(model).ToString(), item.PropertyType), null);
                }
                else
                {
                    Type genericTypeDefinition = item.PropertyType.GetGenericTypeDefinition();
                    if (genericTypeDefinition == typeof(Nullable<>))
                    {
                        item.SetValue(obj, item.GetValue(model) == null ? null : Convert.ChangeType(item.GetValue(model).ToString(), Nullable.GetUnderlyingType(item.PropertyType)), null);
                    }
                    else {
                        item.SetValue(obj, item.GetValue(model) == null ? null : Convert.ChangeType(item.GetValue(model), item.PropertyType), null);
                    }
                }
            }
            return obj;
        }
    }
}
