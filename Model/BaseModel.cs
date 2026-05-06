

namespace ElectricalApp
{
    public class BaseModel
    {
        public long Id { get; set; }    
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }=DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
