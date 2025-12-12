using StudentManagement.Modals.Students;
using StudentManagement.Services.Common;

namespace StudentManagement.Services.Student
{
    public interface IStudent
    {
        Task<ApiResponse<StudentDTO>>  createStudentRecord(StudentDTO student);
        Task<ApiResponse<List<StudentDTO>>> getStudents(int pageNumber);

        Task<ApiResponse<List<StudentDTO>>> getStudents();
        Task<ApiResponse<StudentDTO>> getStudentById(string id);
        Task<ApiResponse<StudentDTO>> updateStudent(StudentDTO student);
        Task<ApiResponse<StudentDTO>> deleteStudent(string id);
    }
}
