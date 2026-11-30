using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Application.Contracts;

public sealed class UpdateStudentRequest
{
    [Required, StringLength(200)] public string? Name { get; init; }
    [Required, EmailAddress, StringLength(320)] public string? Email { get; init; }
    [Required, StringLength(100)] public string? Class { get; init; }
}
