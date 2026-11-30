using System.Text.Json;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Infrastructure.Json;

public sealed class JsonStudentRepository(string filePath) : IStudentRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private readonly SemaphoreSlim _lock = new(1, 1);
    public async Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken) => await ReadAsync(cancellationToken);
    public async Task<Student?> GetByIdAsync(string studentId, CancellationToken cancellationToken) => (await ReadAsync(cancellationToken)).FirstOrDefault(s => string.Equals(s.StudentId, studentId, StringComparison.OrdinalIgnoreCase));
    public async Task AddAsync(Student student, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken); try { var students = await ReadUnsafeAsync(cancellationToken); students.Add(student); await WriteUnsafeAsync(students, cancellationToken); } finally { _lock.Release(); }
    }
    public async Task UpdateAsync(Student student, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken); try { var students = await ReadUnsafeAsync(cancellationToken); var index = students.FindIndex(s => string.Equals(s.StudentId, student.StudentId, StringComparison.OrdinalIgnoreCase)); if (index < 0) throw new InvalidOperationException("Student was removed before it could be updated."); students[index] = student; await WriteUnsafeAsync(students, cancellationToken); } finally { _lock.Release(); }
    }
    public async Task DeleteAsync(string studentId, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken); try { var students = await ReadUnsafeAsync(cancellationToken); if (!students.RemoveAll(s => string.Equals(s.StudentId, studentId, StringComparison.OrdinalIgnoreCase)).Equals(1)) throw new InvalidOperationException("Student was removed before it could be deleted."); await WriteUnsafeAsync(students, cancellationToken); } finally { _lock.Release(); }
    }
    private async Task<List<Student>> ReadAsync(CancellationToken token) { await _lock.WaitAsync(token); try { return await ReadUnsafeAsync(token); } finally { _lock.Release(); } }
    private async Task<List<Student>> ReadUnsafeAsync(CancellationToken token)
    {
        if (!File.Exists(filePath)) return [];
        await using var stream = File.OpenRead(filePath);
        return await JsonSerializer.DeserializeAsync<List<Student>>(stream, SerializerOptions, token) ?? [];
    }
    private async Task WriteUnsafeAsync(List<Student> students, CancellationToken token)
    {
        var directory = Path.GetDirectoryName(filePath); if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var temporaryPath = filePath + ".tmp";
        await using (var stream = File.Create(temporaryPath)) await JsonSerializer.SerializeAsync(stream, students, SerializerOptions, token);
        File.Move(temporaryPath, filePath, true);
    }
}
