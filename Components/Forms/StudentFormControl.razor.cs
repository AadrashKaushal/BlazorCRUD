using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using StudentManagement.Modals.Students;
using StudentManagement.Services.Common;

namespace StudentManagement.Components.Forms
{
    public partial class StudentFormControl
    {
        public StudentDTO studentForm { get; set; } = new StudentDTO();
        public bool Loader { get; set; } = true;
        [Parameter] public int? ID { get; set; }
        
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                if(ID != null)
                {
                    await getStudentRecordByID();
                }
                await Task.Delay(2000);
                Loader = false;
                StateHasChanged();
            }
        }
        
        private async Task createStudentRecord()
        {
            ApiResponse<StudentDTO> response = await studentService.createStudentRecord(studentForm);
            if (response.Success)
            {
                await toastr.ToastrMessage(response.Message, "Success", JsRuntime, "success");
                await Task.Delay(3000);
                nav.NavigateTo("/student-list");
            }
            else
            {
                await toastr.ToastrMessage(response.Message, "Error", JsRuntime, "error");
            }
        }
        protected async Task handleFormSubmit()
        {
            if(ID != null)
            {
                await updateStudentRecord();
            }
            else
            {
                await createStudentRecord();
            }
        }

        private async Task updateStudentRecord()
        {
            ApiResponse<StudentDTO> response = await studentService.updateStudent(studentForm);
            if (response.Success)
            {
                await toastr.ToastrMessage(response.Message, "Success", JsRuntime, "success");
                await Task.Delay(3000);
                nav.NavigateTo("/student-list");
            }
            else
            {
                await toastr.ToastrMessage(response.Message, "Error", JsRuntime, "error");
            }
        }

        protected async Task getStudentRecordByID()
        {
            string? id = ID.ToString();

            var response = await studentService.getStudentById(id ?? "0");
            if (response.Success)
            {
                studentForm = response.Result != null ? response.Result : new StudentDTO();
            }
        }


    }
}
