namespace WWI.WebAPI.Data.DTOs
{
    // One page of results plus what the client needs to build Next / Previous
    public class PagedResultDTO<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int Page { get; set; }          // current page (1-based)
        public int PageSize { get; set; }      // items per page (5)
        public int TotalCount { get; set; }    // all orders of the customer
        public int TotalPages { get; set; }    // number of pages
    }
}