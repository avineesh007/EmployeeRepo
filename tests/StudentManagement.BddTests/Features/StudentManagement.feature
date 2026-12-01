@student-management
Feature: Student management
  As an API consumer
  I want to manage student records
  So that student information can be created, retrieved, updated, and removed

  @STUD-9 @positive
  Scenario: Add a student with valid details
    Given the student store is available
    And no student exists with StudentID "S001"
    When the client submits a create request with StudentID "S001", Name "Alex Smith", Email "alex.smith@example.com", and Class "10A"
    Then the API returns a success response
    And the student record is persisted in the JSON file
    And the persisted record contains StudentID "S001", Name "Alex Smith", Email "alex.smith@example.com", and Class "10A"

  @STUD-9 @negative
  Scenario: Reject a student with a duplicate StudentID
    Given the student store contains a student with StudentID "S001"
    When the client submits a create request with StudentID "S001", Name "Alex Smith", Email "alex.smith@example.com", and Class "10A"
    Then the API rejects the request
    And the existing student record is not overwritten

  @STUD-10 @positive
  Scenario: View a student by StudentID
    Given the student store contains a student with StudentID "S001"
    When the client requests the student with StudentID "S001"
    Then the API returns the matching student record
    And the returned record contains StudentID, Name, Email, and Class

  @STUD-11 @positive
  Scenario: Update an existing student with valid replacement details
    Given the student store contains a student with StudentID "S001"
    When the client submits an update for StudentID "S001" with Name "Alex Johnson", Email "alex.johnson@example.com", and Class "11A"
    Then the API updates the student record
    And the change is persisted in the JSON file

  @STUD-11 @negative
  Scenario: Reject an update for an unknown student
    Given the student store does not contain a student with StudentID "S999"
    When the client submits an update for StudentID "S999" with valid replacement fields
    Then the API returns a not-found response
    And no student record is created

  @STUD-11 @positive
  Scenario: Retrieve the saved values after updating a student
    Given the student store contains a student with StudentID "S001"
    And the student has been successfully updated with Name "Alex Johnson", Email "alex.johnson@example.com", and Class "11A"
    When the client retrieves the student with StudentID "S001"
    Then StudentID, Name, Email, and Class reflect the saved values

  @STUD-12 @positive
  Scenario: Delete an existing student
    Given the student store contains a student with StudentID "S001"
    When the client submits a delete request for StudentID "S001"
    Then the API removes the student record from the JSON file
    And the API returns a success response

  @STUD-12 @negative
  Scenario: Confirm a deleted student cannot be retrieved
    Given a student with StudentID "S001" has been successfully deleted
    When the client requests the student with StudentID "S001"
    Then the API returns a not-found response