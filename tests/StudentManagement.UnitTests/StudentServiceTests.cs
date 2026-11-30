using StudentManagement.Application.Contracts;
using StudentManagement.Application.Exceptions;
using StudentManagement.Application.Interfaces;
using StudentManagement.Application.Services;
using StudentManagement.Domain.Entities;
using Xunit;

namespace StudentManagement.UnitTests;

public sealed class StudentServiceTests
{
    private readonly FakeStudentRepository _repository = new();
    private StudentService CreateSut() => new(_repository);

    [Fact]
    public async Task CreateAsync_WithValidRequest_AddsStudentAndReturnsResponse()
    {
        var sut = CreateSut();

        var result = await sut.CreateAsync(CreateRequest(), CancellationToken.None);

        Assert.Equal(new StudentResponse("STU-001", "Ava Gupta", "ava@example.com", "10-A"), result);
        Assert.Equal(new Student("STU-001", "Ava Gupta", "ava@example.com", "10-A"), await _repository.GetByIdAsync("STU-001", CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_TrimsInputValues_BeforeSaving()
    {
        var sut = CreateSut();

        var result = await sut.CreateAsync(CreateRequest(" STU-001 ", " Ava Gupta ", " ava@example.com ", " 10-A "), CancellationToken.None);

        Assert.Equal(new StudentResponse("STU-001", "Ava Gupta", "ava@example.com", "10-A"), result);
    }

    [Fact]
    public async Task CreateAsync_WhenStudentIdAlreadyExists_ThrowsStudentAlreadyExistsException()
    {
        await _repository.AddAsync(Student("STU-001"), CancellationToken.None);
        var sut = CreateSut();

        await Assert.ThrowsAsync<StudentAlreadyExistsException>(
            () => sut.CreateAsync(CreateRequest(), CancellationToken.None));
    }

    [Theory]
    [InlineData(null, "StudentId")]
    [InlineData("", "StudentId")]
    [InlineData("   ", "StudentId")]
    [InlineData(null, "Name")]
    [InlineData("", "Name")]
    [InlineData(null, "Email")]
    [InlineData(" ", "Email")]
    [InlineData(null, "Class")]
    [InlineData("", "Class")]
    public async Task CreateAsync_WhenRequiredValueIsMissing_ThrowsArgumentException(string? value, string parameterName)
    {
        var request = parameterName switch
        {
            "StudentId" => CreateRequest(studentId: value),
            "Name" => CreateRequest(name: value),
            "Email" => CreateRequest(email: value),
            "Class" => CreateRequest(studentClass: value),
            _ => throw new InvalidOperationException()
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateSut().CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllStudents()
    {
        await _repository.AddAsync(Student("STU-001"), CancellationToken.None);
        await _repository.AddAsync(Student("STU-002", "Noah"), CancellationToken.None);

        var result = await CreateSut().GetAllAsync(CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, student => student.StudentId == "STU-001");
        Assert.Contains(result, student => student.StudentId == "STU-002");
    }

    [Fact]
    public async Task GetByIdAsync_WhenStudentExists_ReturnsStudent()
    {
        await _repository.AddAsync(Student("STU-001"), CancellationToken.None);

        var result = await CreateSut().GetByIdAsync("STU-001", CancellationToken.None);

        Assert.Equal(new StudentResponse("STU-001", "Ava", "ava@example.com", "10-A"), result);
    }

    [Fact]
    public async Task GetByIdAsync_WhenStudentDoesNotExist_ThrowsStudentNotFoundException()
    {
        await Assert.ThrowsAsync<StudentNotFoundException>(
            () => CreateSut().GetByIdAsync("UNKNOWN", CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_WhenStudentExists_UpdatesStudentAndReturnsResponse()
    {
        await _repository.AddAsync(Student("STU-001"), CancellationToken.None);
        var request = new UpdateStudentRequest
        {
            Name = "Mia Sharma",
            Email = "mia@example.com",
            Class = "11-B"
        };

        var result = await CreateSut().UpdateAsync("STU-001", request, CancellationToken.None);

        Assert.Equal(new StudentResponse("STU-001", "Mia Sharma", "mia@example.com", "11-B"), result);
        Assert.Equal(new Student("STU-001", "Mia Sharma", "mia@example.com", "11-B"), await _repository.GetByIdAsync("STU-001", CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_WhenStudentDoesNotExist_ThrowsStudentNotFoundException()
    {
        var request = new UpdateStudentRequest { Name = "Mia", Email = "mia@example.com", Class = "11-B" };

        await Assert.ThrowsAsync<StudentNotFoundException>(
            () => CreateSut().UpdateAsync("UNKNOWN", request, CancellationToken.None));
    }

    [Theory]
    [InlineData(null, "Name")]
    [InlineData("", "Name")]
    [InlineData(null, "Email")]
    [InlineData(" ", "Email")]
    [InlineData(null, "Class")]
    [InlineData("", "Class")]
    public async Task UpdateAsync_WhenRequiredValueIsMissing_ThrowsArgumentException(string? value, string parameterName)
    {
        await _repository.AddAsync(Student("STU-001"), CancellationToken.None);
        var request = parameterName switch
        {
            "Name" => new UpdateStudentRequest { Name = value, Email = "new@example.com", Class = "11-B" },
            "Email" => new UpdateStudentRequest { Name = "Mia", Email = value, Class = "11-B" },
            "Class" => new UpdateStudentRequest { Name = "Mia", Email = "new@example.com", Class = value },
            _ => throw new InvalidOperationException()
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateSut().UpdateAsync("STU-001", request, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_WhenStudentExists_RemovesStudent()
    {
        await _repository.AddAsync(Student("STU-001"), CancellationToken.None);

        await CreateSut().DeleteAsync("STU-001", CancellationToken.None);

        Assert.Null(await _repository.GetByIdAsync("STU-001", CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_WhenStudentDoesNotExist_ThrowsStudentNotFoundException()
    {
        await Assert.ThrowsAsync<StudentNotFoundException>(
            () => CreateSut().DeleteAsync("UNKNOWN", CancellationToken.None));
    }

    private static CreateStudentRequest CreateRequest(
        string? studentId = "STU-001",
        string? name = "Ava Gupta",
        string? email = "ava@example.com",
        string? studentClass = "10-A") =>
        new() { StudentId = studentId, Name = name, Email = email, Class = studentClass };

    private static Student Student(string id, string name = "Ava") =>
        new(id, name, "ava@example.com", "10-A");

    private sealed class FakeStudentRepository : IStudentRepository
    {
        private readonly Dictionary<string, Student> _students = new(StringComparer.OrdinalIgnoreCase);

        public Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Student>>(_students.Values.ToList());

        public Task<Student?> GetByIdAsync(string studentId, CancellationToken cancellationToken)
        {
            _students.TryGetValue(studentId, out var student);
            return Task.FromResult(student);
        }

        public Task AddAsync(Student student, CancellationToken cancellationToken)
        {
            _students.Add(student.StudentId, student);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Student student, CancellationToken cancellationToken)
        {
            _students[student.StudentId] = student;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(string studentId, CancellationToken cancellationToken)
        {
            _students.Remove(studentId);
            return Task.CompletedTask;
        }
    }
}
