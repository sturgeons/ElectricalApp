


using System.Collections.Generic;

namespace ElectricalApp
{
    /// <summary>
    /// 分页查询参数（通用）
    /// </summary>
    public class PageQueryParam
    {
        /// <summary>
        /// 当前页码（默认第1页）
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页条数（默认10条）
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 模糊查询条件（键=字段名，值=搜索关键词）
        /// 示例：{"Code": "XS-2026", "Result": "通过"} → 模糊搜索Code包含XS-2026且Result包含通过的记录
        /// </summary>
        public Dictionary<string, string> LikeConditions { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// 条件
        /// </summary>
        public string WhereSql { get; set; }
        /// <summary>
        /// 排序字段名
        /// </summary>
        public string SortField { get; set; }
        /// <summary>
        /// 是否降序（true=降序，false=升序）
        /// </summary>
        public bool SortDesc { get; set; } = true;
    }

    /// <summary>
    /// 分页查询结果（通用）
    /// </summary>
    /// <typeparam name="T">实体类类型</typeparam>
    public class PageResult<T>
    {
        /// <summary>
        /// 当前页数据列表
        /// </summary>
        public List<T> DataList { get; set; } = new List<T>();

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 符合条件的总记录数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPage => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}