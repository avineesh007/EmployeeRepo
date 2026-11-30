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

  @STUD-9 @negative
  Scenario Outline: Reject a student when required data is missing or invalid
    Given the student store is available
    And no student exists with StudentID "S001"
    When the client submits a create request with <student details>
    Then the API returns a validation error
    And no student record is persisted

    Examples:
      | student details |
      | a missing StudentID |
      | a missing Name |
      | a missing Email |
      | a missing Class |
      | an invalid required value |

  @STUD-10 @positive
  Scenario: View all students in the collection
    Given the student store contains student records
    When the client requests the student collection
    Then the API returns the students
    And each returned student contains StudentID, Name, Email, and Class

  @STUD-10 @positive
  Scenario: View a student by StudentID
    Given the student store contains a student with StudentID "S001"
    When the client requests the student with StudentID "S001"
    Then the API returns the matching student record
    And the returned record contains StudentID, Name, Email, and Class

  @STUD-10 @negative
  Scenario: Return not found when viewing an unknown student
    Given the student store does not contain a student with StudentID "S999"
    When the client requests the student with StudentID "S999"
    Then the API returns a not-found response

  @STUD-10 @negative
  Scenario Outline: Report a server error when the student store cannot be read
    Given the student store is <store condition>
    When the client requests student information
    Then the API returns an appropriate server error
    And the response does not expose sensitive implementation details

    Examples:
      | store condition |
      | unavailable |
      | malformed |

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

  @STUD-11 @negative
  Scenario Outline: Reject an update with invalid or incomplete replacement data
    Given the student store contains a student with StudentID "S001" and saved details
    When the client submits an update for StudentID "S001" with <replacement data>
    Then the API returns a validation error
    And the existing student record remains unchanged

    Examples:
      | replacement data |
      | invalid replacement fields |
      | incomplete replacement fields |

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
  Scenario: Return not found when deleting an unknown student
    Given the student store does not contain a student with StudentID "S999"
    When the client submits a delete request for StudentID "S999"
    Then the API returns a not-found response
    And the student store remains unchanged

  @STUD-12 @negative
  Scenario: Confirm a deleted student cannot be retrieved
    Given a student with StudentID "S001" has been successfully deleted
    When the client requests the student with StudentID "S001"
    Then the API returns a not-found response

  @STUD-12 @negative
  Scenario: Report a server error when deletion cannot be persisted
    Given the student store contains a student with StudentID "S001"
    And the JSON persistence operation will fail
    When the client submits a delete request for StudentID "S001"
    Then the API reports a server error
    And the API does not claim successful deletion
