using StudentManagement.Application.Contracts;
using StudentManagement.Application.Exceptions;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Services;

public sealed class StudentService(IStudentRepository repository) : IStudentService
{
    public async Task<StudentResponse> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        var id = Required(request.StudentId, nameof(request.StudentId));
        if (await repository.GetByIdAsync(id, cancellationToken) is not null) throw new StudentAlreadyExistsException(id);
        var student = new Student(id, Required(request.Name, nameof(request.Name)), Required(request.Email, nameof(request.Email)), Required(request.Class, nameof(request.Class)));
        await repository.AddAsync(student, cancellationToken);
        return ToResponse(student);
    }
    public async Task<IReadOnlyList<StudentResponse>> GetAllAsync(CancellationToken cancellationToken) => (await repository.GetAllAsync(cancellationToken)).Select(ToResponse).ToList();
    public async Task<StudentResponse> GetByIdAsync(string studentId, CancellationToken cancellationToken) => ToResponse(await FindAsync(studentId, cancellationToken));
    public async Task<StudentResponse> UpdateAsync(string studentId, UpdateStudentRequest request, CancellationToken cancellationToken)
    {
        var existing = await FindAsync(studentId, cancellationToken);
        var updated = existing with { Name = Required(request.Name, nameof(request.Name)), Email = Required(request.Email, nameof(request.Email)), Class = Required(request.Class, nameof(request.Class)) };
        await repository.UpdateAsync(updated, cancellationToken);
        return ToResponse(updated);
    }
    public async Task DeleteAsync(string studentId, CancellationToken cancellationToken)
    {
        _ = await FindAsync(studentId, cancellationToken);
        await repository.DeleteAsync(studentId, cancellationToken);
    }
    private async Task<Student> FindAsync(string id, CancellationToken token) => await repository.GetByIdAsync(Required(id, nameof(id)), token) ?? throw new StudentNotFoundException(id);
    private static string Required(string? value, string name) => !string.IsNullOrWhiteSpace(value) ? value.Trim() : throw new ArgumentException("Value is required.", name);
    private static StudentResponse ToResponse(Student student) => new(student.StudentId, student.Name, student.Email, student.Class);
}
