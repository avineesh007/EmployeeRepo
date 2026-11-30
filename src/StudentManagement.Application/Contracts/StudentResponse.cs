namespace StudentManagement.Application.Contracts;

public sealed record StudentResponse(string StudentId, string Name, string Email, string Class);
