@Smoke
Feature: LoginTest

A short summary of the feature

Scenario Outline: Login with valid and invalid credentials
	Given the user is on the login page
	When the user enters <userName> and <password> credentials
	Then the login result should be <result>

	Examples:
  | userName           | password  | result													   |
  | kvd@gmail.com      | admin     | My Account                                                |
  | user1			   | wrongpass |  Warning: No match for E-Mail Address and/or Password.    |
  |                    | admin123  | Warning: No match for E-Mail Address and/or Password.     |
  | admin              |           | Warning: No match for E-Mail Address and/or Password.     |


  @tag2
  Scenario Outline: validate login Error message

  Given the user is on the login page
  When the user enters userName "<username>" and password "<password>" credentials from json
  Then verify the login functionality error messages

  Examples:
  | username | password |
  | dummy    | dummy    |