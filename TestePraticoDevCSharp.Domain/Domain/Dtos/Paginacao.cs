namespace TestePraticoDevCSharp.Domain.Dtos
{
    public sealed class Paginacao
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        public int Offset
        {
            get { return (Page <= 1 ? 0 : (Page - 1) * PageSize); }
        }

        public Paginacao(int page, int pageSize)
        {
            Page = page;
            PageSize = pageSize;
        }
    }
}
