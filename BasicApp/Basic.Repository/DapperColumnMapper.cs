using Dapper;
using System;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;

namespace Basic.Repository
{
    public class DapperColumnMapper
    {
        private static readonly ConcurrentDictionary<Type, bool> _mappedTypes = new();

        public static void EnsureTypeMap<T>()
        {
            var type = typeof(T);

            if (_mappedTypes.ContainsKey(type))
                return;

            SqlMapper.SetTypeMap(
                type,
                new CustomPropertyTypeMap(
                    type,
                    (t, columnName) =>
                        t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .FirstOrDefault(prop =>
                                prop.GetCustomAttributes(false)
                                    .OfType<ColumnAttribute>()
                                    .Any(attr =>
                                        string.Equals(attr.Name, columnName,
                                            StringComparison.OrdinalIgnoreCase)
                                    )
                            )
                )
            );

            _mappedTypes[type] = true;
        }
    }
}
