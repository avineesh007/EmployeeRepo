namespace StudentManagement.Application.Exceptions;

public sealed class StudentNotFoundException(string studentId) : Exception($"Student '{studentId}' was not found.");
