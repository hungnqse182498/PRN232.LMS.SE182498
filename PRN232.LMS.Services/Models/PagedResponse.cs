namespace PRN232.LMS.Services.Models
{
    public class PagedResponse<T>
    {
        public IEnumerable<T> Items { get; set; }
        public PaginationMetadata Pagination { get; set; }
    }
}