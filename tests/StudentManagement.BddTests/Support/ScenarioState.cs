using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Reqnroll;
using StudentManagement.BddTests.Support;
using Xunit;

namespace StudentManagement.BddTests.Steps;

[Binding]
public sealed class StudentManagementSteps
{
    private const string SeedId = "S001";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly string _root = Path.Combine(Path.GetTempPath(), "StudentManagementBdd", Guid.NewGuid().ToString("N"));
    private StudentApiFactory? _factory;
    private HttpClient? _client;
    private HttpResponseMessage? _response;
    private JsonNode? _before;
    private JsonNode? _returnedStudent;

    private string StorePath => Path.Combine(_root, "App_Data", "students.json");
    private HttpClient Client => _client ?? throw new InvalidOperationException("API test client was not initialized.");

    [BeforeScenario]
    public void StartApi()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(StorePath)!);
        _factory = new StudentApiFactory(_root);
        _client = _factory.CreateClient();
    }

    [AfterScenario]
    public void StopApi()
    {
        _response?.Dispose();
        _client?.Dispose();
        _factory?.Dispose();
        try { if (Directory.Exists(_root)) Directory.Delete(_root, true); } catch { /* best-effort test cleanup */ }
    }

    [Given("the student store is {word}")]
    public void GivenStoreCondition(string condition)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(StorePath)!);
        if (Directory.Exists(StorePath)) Directory.Delete(StorePath, true);
        if (File.Exists(StorePath)) File.Delete(StorePath);
        if (condition == "available") File.WriteAllText(StorePath, "[]");
        else if (condition == "unavailable") Directory.CreateDirectory(StorePath);
        else if (condition == "malformed") File.WriteAllText(StorePath, "{ this is not valid JSON");
        else throw new ArgumentOutOfRangeException(nameof(condition), condition, "Unknown store condition.");
    }

    [Given("no student exists with StudentID {string}")]
    public void GivenNoStudent(string id)
    {
        EnsureStore();
        SaveStudents(ReadStudents().Where(x => !EqualsId(x, id)).ToList());
    }

    [Given("the student store contains a student with StudentID {string}")]
    [Given("the student store contains a student with StudentID {string} and saved details")]
    public void GivenStoreContainsStudent(string id)
    {
        EnsureStore();
        SaveStudents([Student(id, "Original Student", "original@example.com", "9A")]);
    }

    [Given("the student store contains student records")]
    public void GivenStoreContainsRecords()
    {
        EnsureStore();
        SaveStudents([Student("S001"), Student("S002", "Taylor Brown", "taylor@example.com", "9B")]);
    }

    [Given("the student store does not contain a student with StudentID {string}")]
    public void GivenStoreDoesNotContainStudent(string id)
    {
        EnsureStore();
        SaveStudents(ReadStudents().Where(x => !EqualsId(x, id)).ToList());
    }

    [Given("the student has been successfully updated with Name {string}, Email {string}, and Class {string}")]
    public async Task GivenStudentUpdated(string name, string email, string studentClass)
    {
        _response = await Client.PutAsJsonAsync($"/api/students/{SeedId}", new { Name = name, Email = email, Class = studentClass });
        Assert.Equal(HttpStatusCode.OK, _response.StatusCode);
    }

    [Given("a student with StudentID {string} has been successfully deleted")]
    public async Task GivenStudentDeleted(string id)
    {
        EnsureStore();
        SaveStudents([Student(id)]);
        _response = await Client.DeleteAsync($"/api/students/{id}");
        Assert.Equal(HttpStatusCode.NoContent, _response.StatusCode);
        _response.Dispose();
        _response = null;
    }

    [Given("the JSON persistence operation will fail")]
    public void GivenPersistenceWillFail()
    {
        Directory.CreateDirectory(StorePath + ".tmp");
    }

    [When("the client submits a create request with StudentID {string}, Name {string}, Email {string}, and Class {string}")]
    public async Task WhenCreate(string id, string name, string email, string studentClass)
    {
        _response = await Client.PostAsJsonAsync("/api/students", new { StudentId = id, Name = name, Email = email, Class = studentClass });
    }

    [When("the client submits a create request with a missing StudentID")]
    [When("the client submits a create request with a missing Name")]
    [When("the client submits a create request with a missing Email")]
    [When("the client submits a create request with a missing Class")]
    [When("the client submits a create request with an invalid required value")]
    public async Task WhenInvalidCreate(ScenarioContext scenarioContext)
    {
        object payload;
        var raw = scenarioContext.StepContext.StepInfo.Text; 
        if (raw.Contains("StudentID", StringComparison.OrdinalIgnoreCase))
            payload = new { StudentId = (string?)null, Name = "Alex Smith", Email = "alex.smith@example.com", Class = "10A" };
        else if (raw.Contains("Name", StringComparison.OrdinalIgnoreCase))
            payload = new { StudentId = "S001", Name = (string?)null, Email = "alex.smith@example.com", Class = "10A" };
        else if (raw.Contains("Email", StringComparison.OrdinalIgnoreCase))
            payload = new { StudentId = "S001", Name = "Alex Smith", Email = (string?)null, Class = "10A" };
        else if (raw.Contains("Class", StringComparison.OrdinalIgnoreCase))
            payload = new { StudentId = "S001", Name = "Alex Smith", Email = "alex.smith@example.com", Class = (string?)null };
        else
            payload = new { StudentId = "S001", Name = "Alex Smith", Email = "invalid-email", Class = "10A" };
        _response = await Client.PostAsJsonAsync("/api/students", payload);
    }

    [When("the client requests the student collection")]
    public async Task WhenGetAll() => _response = await Client.GetAsync("/api/students");

    [When("the client requests the student with StudentID {string}")]
    [When("the client retrieves the student with StudentID {string}")]
    public async Task WhenGetById(string id)
    {
        _response = await Client.GetAsync($"/api/students/{id}");
        if (_response.IsSuccessStatusCode)
            _returnedStudent = JsonNode.Parse(await _response.Content.ReadAsStringAsync());
    }

    [When("the client requests student information")]
    public async Task WhenGetCollectionOnBrokenStore() => _response = await Client.GetAsync("/api/students");

    [When("the client submits an update for StudentID {string} with Name {string}, Email {string}, and Class {string}")]
    public async Task WhenUpdate(string id, string name, string email, string studentClass)
    {
        _response = await Client.PutAsJsonAsync($"/api/students/{id}", new { Name = name, Email = email, Class = studentClass });
    }

    [When("the client submits an update for StudentID {string} with valid replacement fields")]
    public async Task WhenUpdateValidReplacement(string id)
    {
        _response = await Client.PutAsJsonAsync($"/api/students/{id}", new { Name = "Alex Johnson", Email = "alex.johnson@example.com", Class = "11A" });
    }

    [When("the client submits an update for StudentID {string} with invalid replacement fields")]
    [When("the client submits an update for StudentID {string} with incomplete replacement fields")]
    public async Task WhenInvalidUpdate(string id, ScenarioContext scenarioContext)
    {
        _before = FindStudent(id)?.DeepClone();
        var incomplete = scenarioContext.StepContext.StepInfo.Text.Contains("incomplete", StringComparison.OrdinalIgnoreCase);
        object payload = incomplete
            ? new { Name = "Alex Johnson", Email = (string?)null, Class = "11A" }
            : new { Name = "Alex Johnson", Email = "invalid-email", Class = "11A" };
        _response = await Client.PutAsJsonAsync($"/api/students/{id}", payload);
    }

    [When("the client submits a delete request for StudentID {string}")]
    public async Task WhenDelete(string id) => _response = await Client.DeleteAsync($"/api/students/{id}");

    [Then("the API returns a success response")]
    public void ThenSuccess() => Assert.True(_response is not null && _response.IsSuccessStatusCode, $"Expected success, got {(int?)_response?.StatusCode}.");

    [Then("the API rejects the request")]
    public void ThenRejected() => Assert.Equal(HttpStatusCode.Conflict, _response!.StatusCode);

    [Then("the API returns a validation error")]
    public void ThenValidationError() => Assert.Equal(HttpStatusCode.BadRequest, _response!.StatusCode);

    [Then("no student record is persisted")]
    public void ThenNoStudentPersisted() => Assert.Empty(ReadStudents());

    [Then("the student record is persisted in the JSON file")]
    public void ThenStudentPersisted() => Assert.Contains(ReadStudents(), x => EqualsId(x, SeedId));

    [Then("the persisted record contains StudentID {string}, Name {string}, Email {string}, and Class {string}")]
    public void ThenPersistedRecord(string id, string name, string email, string studentClass)
    {
        var student = ReadStudents().Single(x => EqualsId(x, id));
        AssertStudent(student, id, name, email, studentClass);
    }

    [Then("the existing student record is not overwritten")]
    public void ThenExistingNotOverwritten()
    {
        var student = ReadStudents().Single(x => EqualsId(x, SeedId));
        AssertStudent(student, SeedId, "Original Student", "original@example.com", "9A");
    }

    [Then("the API returns the students")]
    public async Task ThenStudentsReturned()
    {
        Assert.Equal(HttpStatusCode.OK, _response!.StatusCode);
        var list = await _response.Content.ReadFromJsonAsync<JsonArray>(JsonOptions);
        Assert.NotNull(list);
        Assert.Equal(2, list!.Count);
    }

    [Then("each returned student contains StudentID, Name, Email, and Class")]
    public async Task ThenEachStudentHasFields()
    {
        var list = await _response!.Content.ReadFromJsonAsync<JsonArray>(JsonOptions);
        Assert.NotNull(list);
        foreach (var item in list!)
            foreach (var field in new[] { "studentId", "name", "email", "class" })
                Assert.NotNull(item?[field]);
    }

    [Then("the API returns the matching student record")]
    public void ThenMatchingStudent() => Assert.Equal(HttpStatusCode.OK, _response!.StatusCode);

    [Then("the returned record contains StudentID, Name, Email, and Class")]
    public void ThenReturnedFields()
    {
        Assert.NotNull(_returnedStudent);
        foreach (var field in new[] { "studentId", "name", "email", "class" })
            Assert.NotNull(_returnedStudent![field]);
    }

    [Then("the API returns a not-found response")]
    public void ThenNotFound() => Assert.Equal(HttpStatusCode.NotFound, _response!.StatusCode);

    [Then("the API returns an appropriate server error")]
    [Then("the API reports a server error")]
    public void ThenServerError() => Assert.True((int)_response!.StatusCode >= 500, $"Expected 5xx, got {(int)_response.StatusCode}.");

    [Then("the response does not expose sensitive implementation details")]
    public async Task ThenNoSensitiveDetails()
    {
        var body = await _response!.Content.ReadAsStringAsync();
        Assert.DoesNotContain("System.", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(" at ", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("stacktrace", body, StringComparison.OrdinalIgnoreCase);
    }

    [Then("the API updates the student record")]
    public async Task ThenUpdated()
    {
        Assert.Equal(HttpStatusCode.OK, _response!.StatusCode);
        var result = await _response.Content.ReadFromJsonAsync<JsonNode>(JsonOptions);
        Assert.Equal("Alex Johnson", (string?)result?["name"]);
    }

    [Then("the change is persisted in the JSON file")]
    public void ThenUpdatePersisted()
    {
        var student = ReadStudents().Single(x => EqualsId(x, SeedId));
        AssertStudent(student, SeedId, "Alex Johnson", "alex.johnson@example.com", "11A");
    }

    [Then("no student record is created")]
    public void ThenNoStudentCreated() => Assert.DoesNotContain(ReadStudents(), x => EqualsId(x, "S999"));

    [Then("the existing student record remains unchanged")]
    public void ThenExistingUnchanged()
    {
        Assert.NotNull(_before);
        Assert.Equal(_before!.ToJsonString(), FindStudent(SeedId)!.ToJsonString());
    }

    [Then("StudentID, Name, Email, and Class reflect the saved values")]
    public void ThenSavedValues()
    {
        AssertStudent(_returnedStudent!, SeedId, "Alex Johnson", "alex.johnson@example.com", "11A");
    }

    [Then("the API removes the student record from the JSON file")]
    public void ThenDeletedFromFile() => Assert.DoesNotContain(ReadStudents(), x => EqualsId(x, SeedId));

    [Then("the student store remains unchanged")]
    public void ThenStoreUnchanged() => Assert.Contains(ReadStudents(), x => EqualsId(x, "S001"));

    [Then("the API does not claim successful deletion")]
    public void ThenDeletionNotSuccessful() => Assert.False(_response!.IsSuccessStatusCode);

    private void EnsureStore()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(StorePath)!);
        if (!File.Exists(StorePath)) File.WriteAllText(StorePath, "[]");
    }

    private List<JsonNode> ReadStudents()
    {
        if (!File.Exists(StorePath)) return [];
        return JsonNode.Parse(File.ReadAllText(StorePath))?.AsArray().Where(x => x is not null).Select(x => x!.DeepClone()).ToList() ?? [];
    }

    private void SaveStudents(IEnumerable<JsonNode> students) =>
        File.WriteAllText(StorePath, new JsonArray(students.Select(x => x.DeepClone()).ToArray()).ToJsonString());

    private JsonNode? FindStudent(string id) => ReadStudents().FirstOrDefault(x => EqualsId(x, id));

    private static JsonNode Student(string id, string name = "Alex Smith", string email = "alex.smith@example.com", string studentClass = "10A") =>
        JsonSerializer.SerializeToNode(new { StudentId = id, Name = name, Email = email, Class = studentClass }, JsonOptions)!;

    private static bool EqualsId(JsonNode node, string id) =>
        string.Equals((string?)node["studentId"], id, StringComparison.OrdinalIgnoreCase);

    private static void AssertStudent(JsonNode node, string id, string name, string email, string studentClass)
    {
        Assert.Equal(id, (string?)node["studentId"]);
        Assert.Equal(name, (string?)node["name"]);
        Assert.Equal(email, (string?)node["email"]);
        Assert.Equal(studentClass, (string?)node["class"]);
    }
}
