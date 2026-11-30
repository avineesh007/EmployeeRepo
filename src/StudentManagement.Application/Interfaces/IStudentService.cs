using StudentManagement.Application.Contracts;

namespace StudentManagement.Application.Interfaces;

public interface IStudentService
{
    Task<StudentResponse> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<StudentResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<StudentResponse> GetByIdAsync(string studentId, CancellationToken cancellationToken);
    Task<StudentResponse> UpdateAsync(string studentId, UpdateStudentRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(string studentId, CancellationToken cancellationToken);
}
