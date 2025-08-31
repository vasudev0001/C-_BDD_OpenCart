Feature: AccountRegistration

A short summary of the feature

@tag1
Scenario Outline: As a user I want to register account
	Given the user is on the account registration page
	When user Enter "<FirstName>" "<LastName>" "<Email>" "<Password>"
	And  click on the privacy policy button
	And  click on the continue button
    Then if any field is empty it should display the error messages "<FirstNameErrMsg>", "<LastNameErrMsg>", "<EmailErrMsg>", "<PasswordErrMsg>"
    And validate the account registration <result>

	Examples:
    | FirstName | LastName | Email         | Password | FirstNameErrMsg                      | LastNameErrMsg                      | EmailErrMsg                                 | PasswordErrMsg                                | result                         |
    |           |          |               |          | First Name must be between 1 and 32! | Last Name must be between 1 and 32! | E-Mail Address does not appear to be valid! | Password must be between 4 and 20 characters! |                                |
    | vas       | dev      | kvd@gmail.com | admin    |                                      |                                     |                                             |                                               | Your Account Has Been Created! |