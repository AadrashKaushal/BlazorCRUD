using StudentManagement.Modals.Students;
using StudentManagement.Services.Common;
using StudentManagement.StaticData;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
namespace StudentManagement.Services.Student
{
    public class StudentService : IStudent
    {
        private readonly HttpClient httpClientService;
        public StudentService(HttpClient _http) 
        {
            httpClientService = _http;
        }
        public async Task<ApiResponse<StudentDTO>> createStudentRecord(StudentDTO student)
        {
            ApiResponse<StudentDTO> apiResponse = new ApiResponse<StudentDTO>();
            try
            {
                var json = JsonSerializer.Serialize(student);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClientService.PostAsync("Student", content);

                if (response.IsSuccessStatusCode)
                {
                    // Read and convert JSON into your model
                    var students = await response.Content.ReadFromJsonAsync<StudentDTO>();

                    apiResponse.Result = students;
                    apiResponse.Success = true;
                    apiResponse.Message = "Student enrolled Successfully";
                    apiResponse.StatusCode = (int)response.StatusCode;
                }
                else
                {
                    apiResponse.Success = false;
                    apiResponse.Message = (int)response.StatusCode == 400 ? "Bad Request from the server" : "Failed to enroll student record !!";
                    apiResponse.StatusCode = (int)response.StatusCode;
                }

                return apiResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ApiResponse<StudentDTO>> deleteStudent(string id)
        {
            ApiResponse<StudentDTO> apiResponse = new ApiResponse<StudentDTO>();
            try
            {
                HttpResponseMessage response = await httpClientService.DeleteAsync($"Student/{id}");
                if(response.IsSuccessStatusCode)
                {
                    apiResponse.Success = true;
                    apiResponse.Message = "Record Deleted Successfully";
                    apiResponse.StatusCode = (int)response.StatusCode;
                    var deletedRecord = await response.Content.ReadFromJsonAsync<StudentDTO>();

                    apiResponse.Result = deletedRecord;
                }
                else
                {
                    apiResponse.Success = false;
                    apiResponse.Message = (int)response.StatusCode == 404 ? "No record found !!" : "Failed to delete the record !!";
                    apiResponse.StatusCode = (int)response.StatusCode;
                }

                return apiResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ApiResponse<StudentDTO>> getStudentById(string id)
        {
            ApiResponse<StudentDTO> serviceResponse = new ApiResponse<StudentDTO>();
            try
            {
                HttpResponseMessage response = await httpClientService.GetAsync($"Student/{id}");

                if (response.IsSuccessStatusCode)
                {
                    // Read and convert JSON into your model
                    var students = await response.Content.ReadFromJsonAsync<StudentDTO>();

                    if (students != null )
                    {
                        serviceResponse.Result = students;
                        serviceResponse.Success = true;
                        serviceResponse.Message = "Student Record Loaded Successfully";
                        serviceResponse.StatusCode = (int)response.StatusCode;
                    }
                }
                else
                {
                    serviceResponse.Success = false;
                    serviceResponse.Message = (int)response.StatusCode == 404 ? "No record found" : "Failed to load student record !!";
                    serviceResponse.StatusCode = (int)response.StatusCode;
                }

                return serviceResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ApiResponse<List<StudentDTO>>> getStudents(int pageNumber)
        {
            try
            {
                ApiResponse<List<StudentDTO>> serviceResponse = new ApiResponse<List<StudentDTO>>();
                int limit = Constants.Limit;

                HttpResponseMessage response = await httpClientService.GetAsync($"Student?page={pageNumber}&limit={limit}");

                if (response.IsSuccessStatusCode)
                {
                    // Read and convert JSON into your model
                    var students = await response.Content.ReadFromJsonAsync<List<StudentDTO>>();

                    if (students != null && students.Count > 0)
                    {
                        serviceResponse.Result = students;
                        serviceResponse.Success = true;
                        serviceResponse.Message = "Student Record Loaded Successfully";
                        serviceResponse.StatusCode = (int)response.StatusCode;
                    }
                }
                else
                {
                    serviceResponse.Success = false;
                    serviceResponse.Message = (int)response.StatusCode == 404 ? "No record found" : "Failed to load student record !!";
                    serviceResponse.StatusCode = (int)response.StatusCode;
                }

                return serviceResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ApiResponse<List<StudentDTO>>> getStudents()
        {
            try
            {
                ApiResponse<List<StudentDTO>> serviceResponse = new ApiResponse<List<StudentDTO>>();
                HttpResponseMessage response = await httpClientService.GetAsync("Student");

                if (response.IsSuccessStatusCode)
                {
                    // Read and convert JSON into your model
                    var students = await response.Content.ReadFromJsonAsync<List<StudentDTO>>();

                    if (students != null && students.Count > 0)
                    {
                        serviceResponse.Result = students;
                        serviceResponse.Success = true;
                        serviceResponse.Message = "Student Record Loaded Successfully";
                        serviceResponse.StatusCode = (int)response.StatusCode;
                    }
                }
                else
                {
                    serviceResponse.Success = false;
                    serviceResponse.Message = (int)response.StatusCode == 404 ? "No record found" : "Failed to load student record !!";
                    serviceResponse.StatusCode = (int)response.StatusCode;
                }

                return serviceResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ApiResponse<StudentDTO>> updateStudent(StudentDTO student)
        {
            ApiResponse<StudentDTO> apiResponse = new ApiResponse<StudentDTO>();
            try
            {
                var json = JsonSerializer.Serialize(student);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClientService.PutAsync($"Student/{student.id}", content);

                if (response.IsSuccessStatusCode)
                {
                    // Read and convert JSON into your model
                    var students = await response.Content.ReadFromJsonAsync<StudentDTO>();

                    apiResponse.Result = students;
                    apiResponse.Success = true;
                    apiResponse.Message = "Student Updated Successfully";
                    apiResponse.StatusCode = (int)response.StatusCode;
                }
                else
                {
                    apiResponse.Success = false;
                    apiResponse.Message = (int)response.StatusCode == 400 ? "Bad Request from the server" : "Failed to update student record !!";
                    apiResponse.StatusCode = (int)response.StatusCode;
                }

                return apiResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
