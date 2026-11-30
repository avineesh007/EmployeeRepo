namespace StudentManagement.Application.Exceptions;

public sealed class StudentAlreadyExistsException(string studentId) : Exception($"A student with ID '{studentId}' already exists.");
