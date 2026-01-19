using Dapper;
using Microsoft.Extensions.Configuration;
using Misa.Core.Attribute;
using Misa.Core.DTO;
using Misa.Core.Entity;
using Misa.Core.Enum;
using Misa.Core.Helper;
using Misa.Core.Interface.Repository;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Misa_Infrastructure.Repository
{
    public class ShiftRepo : BaseRepo<Shift>, IShiftRepo
    {
        //Kết nối tới database
        public ShiftRepo(IConfiguration configuration)
            : base(configuration, "Shift")
        {
        }
        /// <summary>
        /// Phân trang (hàm test)
        /// </summary>
        public List<Shift> GetPaging(int pageIndex, int pageSize)
        {
            using var conn = new MySqlConnection(_connectionString);

            if (pageIndex < 1) pageIndex = 1;
            if (pageSize <= 0) pageSize = 10;

            var offset = (pageIndex - 1) * pageSize;

            var sql = $@"
                SELECT *
                FROM {GetTableName()}
                ORDER BY created_date DESC
                LIMIT @limit OFFSET @offset
            ";

            return conn.Query<Shift>(sql, new
            {
                limit = pageSize,
                offset
            }).ToList();
        }

        /// <summary>
        /// Lấy ca theo mã
        /// </summary>
        public Shift GetByShiftCode(string shiftCode)
        {
            using var conn = new MySqlConnection(_connectionString);

            var sql = $@"SELECT *FROM {GetTableName()} WHERE shift_code = @shiftCode";

            var param = new DynamicParameters();
            param.Add("@shiftCode", shiftCode);

            // Trả về 1 Shift hoặc null nếu không tìm thấy
            return conn.QueryFirstOrDefault<Shift>(sql, param);
        }

        /// <summary>
        /// Lọc, sort theo thứ tự client gửi, phân trang, trả về PageResultDTO
        /// </summary>
        public PageResultDTO<Shift> GetByFilter(
    ShiftFilterDTO? filter,
    int? pageIndex = null,
    int? pageSize = null)
        {
            using var conn = new MySqlConnection(_connectionString);

            // ================= PAGING SETUP =================
            int pIndex = pageIndex ?? 1;
            int pSize = pageSize ?? 10;

            if (pIndex < 1) pIndex = 1;
            if (pSize <= 0) pSize = 10;

            int offset = (pIndex - 1) * pSize;

            // ================= SQL BASE =================
            var sql = new StringBuilder($"SELECT * FROM {GetTableName()} WHERE 1=1 ");
            var countSql = new StringBuilder($"SELECT COUNT(*) FROM {GetTableName()} WHERE 1=1 ");

            var parameters = new DynamicParameters();
            var entityType = typeof(Shift);

            // ================= FILTER =================
            if (filter != null)
            {
                // ============ GLOBAL SEARCH ============
                if (!string.IsNullOrWhiteSpace(filter.KeyWord))
                {
                    string kw = $"%{filter.KeyWord.Trim()}%";
                    string lowerKw = filter.KeyWord.Trim().ToLower();

                    var globalConditions = new List<string>();

                    globalConditions.Add("shift_code LIKE @kw");
                    globalConditions.Add("shift_name LIKE @kw");
                    globalConditions.Add("created_by LIKE @kw");
                    globalConditions.Add("modified_by LIKE @kw");

                    parameters.Add("@kw", kw);

                    // ---- ENUM InactiveStatus ----
                    foreach (InactiveStatus status in Enum.GetValues(typeof(InactiveStatus)))
                    {
                        string description =
                            StatusEnumHelper.GetDescription(status).ToLower();

                        if (description.Contains(lowerKw))
                        {
                            string paramName = $"@status{(int)status}";
                            globalConditions.Add($"inactive = {paramName}");
                            parameters.Add(paramName, (int)status);
                        }
                    }

                    string searchClause =
                        " AND ( " + string.Join(" OR ", globalConditions) + " ) ";

                    sql.Append(searchClause);
                    countSql.Append(searchClause);
                }

                // ============ COLUMN FILTER ============
                foreach (var filterProp in filter.GetType().GetProperties())
                {
                    if (filterProp.Name == nameof(ShiftFilterDTO.Sorts))
                        continue;

                    var value = filterProp.GetValue(filter);
                    if (value == null)
                        continue;

                    string entityPropName = filterProp.Name.Replace("Filter", "");
                    var entityProp = entityType.GetProperty(entityPropName);
                    if (entityProp == null)
                        continue;

                    var columnAttr = entityProp.GetCustomAttribute<ColumnName>();
                    if (columnAttr == null)
                        continue;

                    string columnName = columnAttr.Name;

                    // ---------- STRING ----------
                    if (entityProp.PropertyType == typeof(string))
                    {
                        if (string.IsNullOrWhiteSpace(value as string))
                            continue;

                        var filterType = (StringFilterType)(
                            filter.GetType()
                                .GetProperty(entityPropName + "Filter")
                                ?.GetValue(filter)
                                ?? StringFilterType.None
                        );

                        if (filterType == StringFilterType.None)
                            continue;

                        if (filterType == StringFilterType.Contains)
                        {
                            sql.Append($" AND {columnName} LIKE @{columnName} ");
                            countSql.Append($" AND {columnName} LIKE @{columnName} ");
                            parameters.Add($"@{columnName}", $"%{value}%");
                        }
                        else if (filterType == StringFilterType.NotContains)
                        {
                            sql.Append($" AND {columnName} NOT LIKE @{columnName} ");
                            countSql.Append($" AND {columnName} NOT LIKE @{columnName} ");
                            parameters.Add($"@{columnName}", $"%{value}%");
                        }
                        else if (filterType == StringFilterType.StartsWith)
                        {
                            sql.Append($" AND {columnName} LIKE @{columnName} ");
                            countSql.Append($" AND {columnName} LIKE @{columnName} ");
                            parameters.Add($"@{columnName}", $"{value}%");
                        }
                        else if (filterType == StringFilterType.EndsWith)
                        {
                            sql.Append($" AND {columnName} LIKE @{columnName} ");
                            countSql.Append($" AND {columnName} LIKE @{columnName} ");
                            parameters.Add($"@{columnName}", $"%{value}");
                        }
                    }

                    // ---------- DECIMAL / DATE / TIME ----------
                    else if (entityProp.PropertyType == typeof(DateTime) || entityProp.PropertyType == typeof(DateTime?))
                    {
                        var filterType = (NumberDateFilterType)(
                            filter.GetType()
                                .GetProperty(entityPropName + "Filter")
                                ?.GetValue(filter) ?? NumberDateFilterType.None
                        );

                        if (filterType == NumberDateFilterType.None)
                            continue;

                        if (!DateTime.TryParse(value.ToString(), out var date))
                            continue;

                        var fromDate = date.Date;
                        var toDate = fromDate.AddDays(1);

                        if (filterType == NumberDateFilterType.Equal)
                        {
                            sql.Append($@"
                            AND {columnName} >= @{columnName}_from
                            AND {columnName} <  @{columnName}_to
                        ");

                            countSql.Append($@"
                            AND {columnName} >= @{columnName}_from
                            AND {columnName} <  @{columnName}_to
                        ");

                            parameters.Add($"@{columnName}_from", fromDate);
                            parameters.Add($"@{columnName}_to", toDate);
                        }
                        else if (filterType == NumberDateFilterType.NotEqual)
                        {
                            sql.Append($@"
                            AND (
                                {columnName} < @{columnName}_from
                                OR {columnName} >= @{columnName}_to
                            )
                        ");

                            countSql.Append($@"
                            AND (
                                {columnName} < @{columnName}_from
                                OR {columnName} >= @{columnName}_to
                            )
                        ");

                            parameters.Add($"@{columnName}_from", fromDate);
                            parameters.Add($"@{columnName}_to", toDate);
                        }
                        else if (filterType == NumberDateFilterType.LessThan)
                        {
                            sql.Append($" AND {columnName} < @{columnName}_from ");
                            countSql.Append($" AND {columnName} < @{columnName}_from ");
                            parameters.Add($"@{columnName}_from", fromDate);
                        }
                        else if (filterType == NumberDateFilterType.LessThanOrEqual)
                        {
                            sql.Append($" AND {columnName} < @{columnName}_to ");
                            countSql.Append($" AND {columnName} < @{columnName}_to ");
                            parameters.Add($"@{columnName}_to", toDate);
                        }
                        else if (filterType == NumberDateFilterType.GreaterThan)
                        {
                            sql.Append($" AND {columnName} >= @{columnName}_to ");
                            countSql.Append($" AND {columnName} >= @{columnName}_to ");
                            parameters.Add($"@{columnName}_to", toDate);
                        }
                        else if (filterType == NumberDateFilterType.GreaterThanOrEqual)
                        {
                            sql.Append($" AND {columnName} >= @{columnName}_from ");
                            countSql.Append($" AND {columnName} >= @{columnName}_from ");
                            parameters.Add($"@{columnName}_from", fromDate);
                        }
                    }
                    else if (entityProp.PropertyType == typeof(decimal) || entityProp.PropertyType == typeof(decimal?))
                    {
                        var filterType = (NumberDateFilterType)(
                            filter.GetType()
                                .GetProperty(entityPropName + "Filter")
                                ?.GetValue(filter) ?? NumberDateFilterType.None
                        );

                        if (filterType == NumberDateFilterType.None)
                            continue;

                        if (!decimal.TryParse(value?.ToString(), out var decimalValue))
                            continue;

                        decimalValue = Math.Round(decimalValue, 2);

                        if (filterType == NumberDateFilterType.Equal)
                        {
                        sql.Append($@"
                            AND ROUND({columnName}, 2) = @{columnName}
                        ");
                                            countSql.Append($@"
                            AND ROUND({columnName}, 2) = @{columnName}
                        ");
                            
                            parameters.Add($"@{columnName}", decimalValue);
                        }
                        else
                        {
                            string op = filterType switch
                            {
                                NumberDateFilterType.NotEqual => "<>",
                                NumberDateFilterType.LessThan => "<",
                                NumberDateFilterType.LessThanOrEqual => "<=",
                                NumberDateFilterType.GreaterThan => ">",
                                NumberDateFilterType.GreaterThanOrEqual => ">=",
                                _ => null
                            };

                            if (op == null)
                                continue;

                        sql.Append($@"
                            AND ROUND({columnName}, 2) {op} @{columnName}
                        ");
                                            countSql.Append($@"
                            AND ROUND({columnName}, 2) {op} @{columnName}
                        ");

                            parameters.Add($"@{columnName}", decimalValue);
                        }
                    }


                    // ---------- BOOL ----------
                    else if (entityProp.PropertyType == typeof(bool))
                    {
                        sql.Append($" AND {columnName} = @{columnName} ");
                        countSql.Append($" AND {columnName} = @{columnName} ");
                        parameters.Add($"@{columnName}", value);
                    }
                }

                // ============ SORT ============
                if (filter.Sorts != null && filter.Sorts.Count > 0)
                {
                    var orderClauses = new List<string>();

                    foreach (var sort in filter.Sorts)
                    {
                        if (sort.Order == SortOrder.None)
                            continue;

                        var prop = entityType.GetProperty(sort.Field);
                        if (prop == null)
                            continue;

                        var colAttr = prop.GetCustomAttribute<ColumnName>();
                        if (colAttr == null)
                            continue;

                        if (sort.Order == SortOrder.Asc)
                            orderClauses.Add($"{colAttr.Name} ASC");
                        else
                            orderClauses.Add($"{colAttr.Name} DESC");
                    }

                    if (orderClauses.Count > 0)
                    {
                        sql.Append(" ORDER BY " + string.Join(", ", orderClauses));
                    }
                }
            }

            // ================= PAGING =================
            if (pageIndex.HasValue && pageSize.HasValue)
            {
                sql.Append(" LIMIT @Offset, @PageSize ");
                parameters.Add("@Offset", offset);
                parameters.Add("@PageSize", pSize);
            }

            // ================= EXECUTE =================
            var items = conn.Query<Shift>(sql.ToString(), parameters).ToList();
            var totalItems = conn.ExecuteScalar<int>(countSql.ToString(), parameters);

            return new PageResultDTO<Shift>
            {
                Items = items,
                TotalItems = totalItems,
                PageIndex = pIndex,
                PageSize = pageSize ?? totalItems,
                TotalPages = pageSize.HasValue
                    ? (int)Math.Ceiling((double)totalItems / pSize)
                    : 1
            };
        }

        /// <summary>
        /// Đổi trạng thái list các ca
        /// </summary>
        public int ChangeStatusMultipleShift(bool inactive, MultipleShiftProcessDTO shiftProcessDTO)
        {
            if (shiftProcessDTO.ShiftId == null || !shiftProcessDTO.ShiftId.Any()) return 0;

            using var conn = new MySqlConnection(_connectionString);

            var tableName = GetTableName();
            var keyColumn = GetColumnName(GetKeyProperty());

            var sql = $"UPDATE {tableName} SET inactive = @Status WHERE {keyColumn} IN @Ids";

            var result = conn.Execute(sql, new
            {
                Status = inactive,
                Ids = shiftProcessDTO.ShiftId
            });

            return result;
        }

    }
}
