using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Contracts;
using StudentManagement.Application.Exceptions;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/students")]
public sealed class StudentsController(IStudentService service, ILogger<StudentsController> logger) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(StudentResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<StudentResponse>> Create(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        try {  var student = await service.CreateAsync(request, cancellationToken); return CreatedAtAction(nameof(GetById), new { studentId = student.StudentId }, student); }
        catch (StudentAlreadyExistsException exception) { logger.LogInformation(exception, "Create rejected because student already exists"); return Conflict(new ProblemDetails { Title = "Student already exists", Status = StatusCodes.Status409Conflict }); }
    }
    [HttpGet]
    public Task<IReadOnlyList<StudentResponse>> GetAll(CancellationToken cancellationToken) => service.GetAllAsync(cancellationToken);
    [HttpGet("{studentId}")]
    public async Task<ActionResult<StudentResponse>> GetById(string studentId, CancellationToken cancellationToken)
    {
        try { return Ok(await service.GetByIdAsync(studentId, cancellationToken)); } catch (StudentNotFoundException) { return NotFound(); }
    }
    [HttpPut("{studentId}")]
    public async Task<ActionResult<StudentResponse>> Update(string studentId, UpdateStudentRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await service.UpdateAsync(studentId, request, cancellationToken)); } catch (StudentNotFoundException) { return NotFound(); }
    }
    [HttpDelete("{studentId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(string studentId, CancellationToken cancellationToken)
    {
        try { await service.DeleteAsync(studentId, cancellationToken); return NoContent(); } catch (StudentNotFoundException) { return NotFound(); }
    }
}
