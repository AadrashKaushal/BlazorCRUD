using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using StudentManagement.Modals.Students;
using StudentManagement.Services.Common;
using StudentManagement.StaticData;

namespace StudentManagement.Components.Lists
{
    public partial class StudentListComponent 
    {
        public List<StudentDTO> StudentRecord { get; set; } = new List<StudentDTO>();
        public double TotalRecord { get; set; }

        bool isLoading = true;

        public int PageNumber { get; set; } = 1;

        int totalPages;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {

                await getStudentRecord();
                await getAllStudentRecords();
                StateHasChanged();
            }
        }

        protected async Task getStudentRecord()
        {
            ApiResponse<List<StudentDTO>> response = await studentService.getStudents(PageNumber);

            if (response.Success == true)
            {
                StudentRecord = response.Result != null ? response.Result : StudentRecord;
            }
            isLoading = false;
        }

        protected async Task getAllStudentRecords()
        {
            ApiResponse<List<StudentDTO>> response = await studentService.getStudents();

            if (response.Success == true)
            {
                TotalRecord = response.Result != null ? response.Result.Count : StudentRecord.Count;
                calculateTotalPages();
            }
        }

        protected async Task HandlePageNumber(string changeValueType)
        {
            if (changeValueType == "inc")
            {
                PageNumber++;
            }
            else
            {
                PageNumber--;
            }
            calculateTotalPages();
            await getStudentRecord();
        }

        protected async Task deleteStudentRecord(string id)
        {
            var response = await studentService.deleteStudent(id);

            PageNumber = 1;
            await getStudentRecord();
            await getAllStudentRecords();

            await toastr.ToastrMessage(response.Message,"Success",JsRuntime,"success");

        }

        protected void calculateTotalPages()
        {
            totalPages = (int)Math.Ceiling(TotalRecord / Constants.Limit);
        }

        protected void patchStudentRecordByID(string id)
        {
            nav.NavigateTo($"/student-form/{id}");
        }
    }
}
