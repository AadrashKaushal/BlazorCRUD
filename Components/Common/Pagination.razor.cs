using Microsoft.AspNetCore.Components;

namespace StudentManagement.Components.Common
{
    public partial class Pagination
    {
        [Parameter]
        public int PageNumber { get; set; }

        [Parameter]
        public EventCallback<string> HandlePageChange { get; set; }

        [Parameter]
        public int TotalPages { get; set; }
    }
}
