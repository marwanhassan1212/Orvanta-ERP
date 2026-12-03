namespace Orvanta.ViewModels
{
    public class EmployeeListViewModel
    {
        public List<EmployeeListItemViewModel> Employees { get; set; } = new();
        public string? SearchTerm { get; set; }
        public bool? IsActive { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalEmployees { get; set; }
        public int PageSize { get; set; } = 10;
    }
}