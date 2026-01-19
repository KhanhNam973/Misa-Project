namespace Misa.Core.DTO
{
    public class PageResultDTO<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalItems { get; set; }    // Tổng số item thỏa filter
        public int PageIndex { get; set; }     // Trang hiện tại
        public int PageSize { get; set; }      // Số item/trang
        public int TotalPages { get; set; }    // Tổng số trang
    }
}
