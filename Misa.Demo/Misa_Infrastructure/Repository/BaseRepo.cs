using Dapper;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using Misa.Core.Attribute;
using Misa.Core.Interface.Repository;
using System.Reflection;

namespace Misa_Infrastructure.Repository
{
    public class BaseRepo<T> : IBaseRepo<T>
    {
        protected readonly string _connectionString;

        public BaseRepo(IConfiguration configuration, string connectionKey = "Default")
        {
            _connectionString = configuration.GetConnectionString(connectionKey)
                ?? throw new Exception($"Không tìm thấy connection string: {connectionKey}");
        }

        #region Helper
        /// <summary>
        /// Lấy tên bảng
        /// </summary>
        protected string GetTableName()
        {
            var attr = typeof(T).GetCustomAttribute<TableName>();
            return attr != null ? attr.Name : typeof(T).Name;
        }
     
        /// <summary>
        /// Lấy tên cột
        /// </summary>
        protected string GetColumnName(PropertyInfo prop)
        {
            var attr = prop.GetCustomAttribute<ColumnName>();
            return attr != null ? attr.Name : prop.Name;
        }

        /// <summary>
        /// Lấy khóa chính
        /// </summary>
        protected PropertyInfo GetKeyProperty()
        {
            return typeof(T).GetProperties()
                .First(p => p.Name.EndsWith("Id"));
        }

        #endregion
        /// <summary>
        /// Lấy tất cả dữ liệu trong bảng
        /// </summary>
        public List<T> GetAll()
        {
            using var conn = new MySqlConnection(_connectionString);
            var sql = $"SELECT * FROM {GetTableName()}";
            return conn.Query<T>(sql).ToList();
        }

        /// <summary>
        /// Lấy item theo mã khóa
        /// </summary>
        public T GetById(string id)
        {
            using var conn = new MySqlConnection(_connectionString);

            var keyProp = GetKeyProperty();                 // ShiftId
            var keyColumn = GetColumnName(keyProp);         // shift_id

            var sql = $@"
            SELECT * FROM {GetTableName()}
            WHERE {keyColumn} = @id";

            var param = new DynamicParameters();
            param.Add("@id", id);

            return conn.QueryFirstOrDefault<T>(sql, param);
        }
        /// <summary>
        /// Thêm dữ liệu (item) vào bảng
        /// </summary>
        public T Insert(T entity)
        {
            using var conn = new MySqlConnection(_connectionString);

            var props = typeof(T).GetProperties();
            var keyProp = GetKeyProperty();

            var columns = new List<string>();
            var values = new List<string>();
            var parameters = new DynamicParameters();

            foreach (var prop in props)
            {
                // Nếu là khóa chính Guid thì tự sinh
                if (prop == keyProp && prop.PropertyType == typeof(Guid))
                {
                    var val = (Guid) prop.GetValue(entity);
                    if (val == Guid.Empty)
                    {
                        prop.SetValue(entity, Guid.NewGuid());
                    }
                }

                var columnName = GetColumnName(prop);

                columns.Add(columnName);
                values.Add("@" + prop.Name);
                parameters.Add("@" + prop.Name, prop.GetValue(entity));
            }

            var sql = $@"
            INSERT INTO {GetTableName()}
            ({string.Join(",", columns)})
            VALUES ({string.Join(",", values)})";
            conn.Execute(sql, parameters);
            return entity;
        }
        /// <summary>
        /// Cập nhập dữ liệu (item) trong bảng
        /// </summary>
        public T Update(T entity)
        {
            using var conn = new MySqlConnection(_connectionString);

            var keyProp = GetKeyProperty();

            var setClause = new List<string>();
            var parameters = new DynamicParameters();

            foreach (var prop in typeof(T).GetProperties())
            {
                if (prop == keyProp) continue;

                setClause.Add($"{GetColumnName(prop)} = @{prop.Name}");
                parameters.Add("@" + prop.Name, prop.GetValue(entity));
            }

            parameters.Add("@" + keyProp.Name, keyProp.GetValue(entity));

            var sql = $@"
                UPDATE {GetTableName()}
                SET {string.Join(",", setClause)}
                WHERE {GetColumnName(keyProp)} = @{keyProp.Name}
            ";

            conn.Execute(sql, parameters);
            return entity;
        }
        /// <summary>
        /// Xóa dữ liệu (item) trong bảng bằng id
        /// </summary>
        public bool Delete(string id)
        {
            using var conn = new MySqlConnection(_connectionString);

            var keyProp = GetKeyProperty();                 
            var keyColumn = GetColumnName(keyProp);      

            var sql = $@"
            DELETE FROM {GetTableName()}
            WHERE {keyColumn} = @id";

            var param = new DynamicParameters();
            param.Add("@id", id);

            var affected = conn.Execute(sql, param);
            return affected > 0;
        }
        /// <summary>
        /// Xóa nhiều item trong dữ liệu
        /// </summary>
        public int DeleteMultiple(List<String> ids)
        {
            if (ids.Count <= 0) return 0;

            using var conn = new MySqlConnection(_connectionString);
            var keyProp = GetKeyProperty();
            var keyColumn = GetColumnName(keyProp);
            var sql = $"DELETE FROM {GetTableName()} where {keyColumn} IN @Ids";
            var result = conn.Execute(sql, new { Ids = ids });
            return result;

        }

    }
}
