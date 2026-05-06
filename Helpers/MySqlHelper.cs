using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Dapper;
using Dapper.Contrib.Extensions;
using MySqlConnector;
using Newtonsoft.Json;

namespace ElectricalApp
{
    /// <summary>
    /// 通用仓储基类（封装Dapper+MySQL的CRUD，无需手写SQL）
    /// </summary>
    /// <typeparam name="T">实体类类型（对应数据库表）</typeparam>
    public class BaseRepository<T> where T : class, new()
    {
        // 数据库连接字符串（上位机建议配置在app.config中）
        private readonly string _connStr = System.Configuration.ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;


        #region 通用查询
        /// <summary>
        /// 查询所有数据
        /// </summary>
        public List<T> GetAll()
        {
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                return conn.GetAll<T>().ToList();
            }
        }

        /// <summary>
        /// 根据主键查询单条数据
        /// </summary>
        public T GetById(object id)
        {
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                return conn.Get<T>(id);
            }
        }

        /// <summary>
        /// 条件查询（简化版，避免手写复杂SQL，适合简单条件）
        /// </summary>
        public List<T> QueryWhere(string whereSql, object param = null)
        {
            string tableName = GetTableName();
            string sql = $"SELECT * FROM {tableName} WHERE {whereSql}";
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                return conn.Query<T>(sql, param).ToList();
            }
        }

        public int Count(string whereSql)
        {
            string tableName = GetTableName();
            string sql = $"SELECT COUNT(*) FROM {tableName} WHERE {whereSql}";
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                return conn.ExecuteScalar<int>(sql);
            }
        }
        #endregion

        #region 通用新增
        /// <summary>
        /// 新增单条数据（返回自增主键）
        /// </summary>
        public long Insert(T entity)
        {
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                return conn.Insert(entity);
            }
        }

        /// <summary>
        /// 批量新增
        /// </summary>
        public void InsertBatch(IEnumerable<T> entities)
        {
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                conn.Insert(entities);
            }
        }
        #endregion

        #region 通用修改
        /// <summary>
        /// 修改单条数据（根据主键）
        /// </summary>
        public bool Update(T entity)
        {
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                return conn.Update(entity);
            }
        }

        /// <summary>
        /// 批量修改
        /// </summary>
        public bool UpdateBatch(IEnumerable<T> entities)
        {
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                return conn.Update(entities);
            }
        }
        #endregion

        #region 通用删除
        /// <summary>
        /// 根据主键删除
        /// </summary>
        public bool DeleteById(object id)
        {
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                var entity = conn.Get<T>(id);
                LogService.BusinessLog.Insert(new BusinessLogModel
                {
                    Id = Utils.GetId(),
                    BusinessId = id.ToString() ?? "",
                    Log = JsonConvert.SerializeObject(entity),
                    Remark = "DeleteById",
                    CreateTime = DateTime.Now
                });
                return conn.Delete(entity);
            }
        }

        /// <summary>
        /// 删除单条数据
        /// </summary>
        public bool Delete(T entity)
        {
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                LogService.BusinessLog.Insert(new BusinessLogModel
                {
                    Id = Utils.GetId(),
                    BusinessId = (entity as BaseModel)?.Id.ToString() ?? "",
                    Log = JsonConvert.SerializeObject(entity),
                    Remark = "Delete",
                    CreateTime = DateTime.Now
                });
                return conn.Delete(entity);
            }
        }
        #endregion

        #region 辅助方法（获取表名）
        /// <summary>
        /// 获取实体类对应的数据库表名（优先取[Table]特性，无则取类名）
        /// </summary>
        private string GetTableName()
        {
            var tableAttr = typeof(T).GetCustomAttributes(typeof(TableAttribute), false).FirstOrDefault() as TableAttribute;
            return tableAttr?.Name ?? typeof(T).Name;
        }
        #endregion




        /// <summary>
        /// 通用分页+模糊查询（核心方法）
        /// </summary>
        /// <param name="param">分页+模糊查询参数</param>
        /// <returns>分页结果</returns>
        public PageResult<T> QueryPage(PageQueryParam param)
        {
            // 1. 基础参数校验
            if (param.PageIndex < 1) param.PageIndex = 1;
            if (param.PageSize < 1) param.PageSize = 10;
            int offset = (param.PageIndex - 1) * param.PageSize;

            // 2. 获取表名
            string tableName = GetTableName();

            // 3. 拼接WHERE模糊查询条件
            StringBuilder whereSql = new StringBuilder("1=1"); // 恒成立条件，方便拼接AND
            DynamicParameters sqlParams = new DynamicParameters(); // 存储参数，避免SQL注入

            if (param.LikeConditions != null && param.LikeConditions.Count > 0)
            {
                foreach (var kv in param.LikeConditions)
                {
                    string fieldName = kv.Key; // 数据库字段名（需和实体类属性名一致）
                    string keyword = kv.Value; // 搜索关键词
                    if (string.IsNullOrWhiteSpace(keyword)) continue;

                    // 拼接 LIKE 条件：如 Code LIKE @Code
                    whereSql.Append($" AND {fieldName} LIKE @{fieldName}");
                    // 参数值：%关键词%（模糊匹配）
                    sqlParams.Add(fieldName, $"%{keyword}%");
                }
            }
            if (!string.IsNullOrEmpty(param.WhereSql))
            {
                whereSql.Append($" AND {param.WhereSql} ");
            }


            StringBuilder orderBySql = new StringBuilder();
            // 检查是否有排序字段
            if (!string.IsNullOrWhiteSpace(param.SortField))
            {
                // 基础排序字段（做简单的防注入处理，只保留字母、数字和下划线）
                string safeSortField = System.Text.RegularExpressions.Regex.Replace(param.SortField, @"[^a-zA-Z0-9_]", "");
                if (!string.IsNullOrEmpty(safeSortField))
                {
                    // 排序方式，默认升序
                    string sortDirection = param.SortDesc ? "DESC" : "ASC";
                    orderBySql.Append($" ORDER BY {safeSortField} {sortDirection}");
                }
            }
            else
            {
                // 默认排序（可选：可以根据业务需求设置默认排序字段，比如主键ID）
                orderBySql.Append(" ORDER BY Id DESC");
            }

            // 4. 拼接分页查询SQL
            string selectSql = $"SELECT * FROM {tableName} WHERE {whereSql} {orderBySql} LIMIT @Offset, @PageSize";
            // 拼接总条数查询SQL
            string countSql = $"SELECT COUNT(1) FROM {tableName} WHERE {whereSql}";

            // 5. 添加分页参数
            sqlParams.Add("Offset", offset);
            sqlParams.Add("PageSize", param.PageSize);

            // 6. 执行查询
            using (IDbConnection conn = new MySqlConnection(_connStr))
            {
                conn.Open();

                PageResult<T> result = new PageResult<T>
                {
                    PageIndex = param.PageIndex,
                    PageSize = param.PageSize,
                    // 查询当前页数据
                    DataList = conn.Query<T>(selectSql, sqlParams).ToList(),
                    // 查询总记录数
                    TotalCount = conn.QueryFirst<int>(countSql, sqlParams)
                };
                return result;
            }
        }

        /// <summary>
        /// 异步版本
        /// </summary>
        public async Task<PageResult<T>> QueryPageAsync(PageQueryParam param)
        {
            if (param.PageIndex < 1) param.PageIndex = 1;
            if (param.PageSize < 1) param.PageSize = 10;
            int offset = (param.PageIndex - 1) * param.PageSize;

            string tableName = GetTableName();
            StringBuilder whereSql = new StringBuilder("1=1");
            DynamicParameters sqlParams = new DynamicParameters();

            if (param.LikeConditions != null && param.LikeConditions.Count > 0)
            {
                foreach (var kv in param.LikeConditions)
                {
                    string fieldName = kv.Key;
                    string keyword = kv.Value;
                    if (string.IsNullOrWhiteSpace(keyword)) continue;

                    whereSql.Append($" AND {fieldName} LIKE @{fieldName}");
                    sqlParams.Add(fieldName, $"%{keyword}%");
                }
            }

            string selectSql = $"SELECT * FROM {tableName} WHERE {whereSql} LIMIT @Offset, @PageSize";
            string countSql = $"SELECT COUNT(1) FROM {tableName} WHERE {whereSql}";

            sqlParams.Add("Offset", offset);
            sqlParams.Add("PageSize", param.PageSize);

            using (MySqlConnection conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();

                var dataTask = conn.QueryAsync<T>(selectSql, sqlParams);
                var countTask = conn.QueryFirstAsync<int>(countSql, sqlParams);
                Task.WaitAll(dataTask, countTask);

                return new PageResult<T>
                {
                    PageIndex = param.PageIndex,
                    PageSize = param.PageSize,
                    DataList = (await dataTask).ToList(),
                    TotalCount = await countTask
                };
            }
        }
    }
}

