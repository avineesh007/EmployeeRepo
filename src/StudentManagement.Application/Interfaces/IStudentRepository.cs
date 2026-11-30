using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken);
    Task<Student?> GetByIdAsync(string studentId, CancellationToken cancellationToken);
    Task AddAsync(Student student, CancellationToken cancellationToken);
    Task UpdateAsync(Student student, CancellationToken cancellationToken);
    Task DeleteAsync(string studentId, CancellationToken cancellationToken);
}
