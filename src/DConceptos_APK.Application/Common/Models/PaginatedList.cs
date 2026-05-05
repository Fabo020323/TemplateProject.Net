namespace DConceptos_APK.Application.Common.Models
{
    public class PaginatedList<T>
    {
        public List<T> Items { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int TotalPage { get; set; }

        public PaginatedList(List<T> items, int totalCount, int pageNumber, int totalPage)
        {
            Items = items;
            TotalCount = totalCount;
            PageNumber = pageNumber;
            TotalPage = totalPage;
        }
    }
}