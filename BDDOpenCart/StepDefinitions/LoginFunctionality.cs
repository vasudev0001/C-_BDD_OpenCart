using BDDOpenCart.CommonsFolder;
using BDDOpenCart.Hooks;
using BDDOpenCart.PageObjects;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.StepDefinitions
{
   
    [Binding]
    internal class LoginFunctionality 
    {
        private IWebDriver? driver;
        private LoginPageObjects? lp;

        public LoginFunctionality()
        {
            driver = TestBase.GetDriver() ?? NunitBaseClass.GetWebDriver();
        }

        [Given("the user is on the login page")]
        public void NavigatingToTheLoginPage()
        {
            HeaderOptions options = new HeaderOptions(driver!);
            options.ClickOnAccountButton();
            options.ClickOnLoginButton();
        }

        [When("the user enters (.*) and (.*) credentials")]
        public void EnterLoginCredentials(string userName, string password)
        {

            lp = new LoginPageObjects(driver);
            lp.SendEmail(userName);
            lp.SendPassword(password);
            lp.ClickOnLoginButton();
        }

        [Then("the login result should be (.*)")]
        public void ThenUserCanSeeHomePage(string message)
        {
            HomePage hp = new HomePage(driver);

            string errorMessage = lp.GetLoginErroMessage();
            string heading =hp.GetHomePageHeading();

            bool assertionMade = false;

            if (!string.IsNullOrEmpty(errorMessage))
            {
                Assert.That(errorMessage, Is.EqualTo(message));
                ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Info($"Login error message is displayed: {errorMessage}");
                assertionMade = true;
            }

            if (!string.IsNullOrEmpty(heading))
            {
                Assert.That(heading, Is.EqualTo(message));
                ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Info($"Home page heading is displayed: {heading}");
                assertionMade = true;
            }
               
            if (!assertionMade)
            {
                ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Fail("Neither error message nor home page heading was found. Possibly broken functionality.");
                Assert.Fail("Neither error message nor home page heading was found. Possibly broken functionality.");
            }  
        }

        [When("the user enters userName \"(.*)\" and password \"(.*)\" credentials from json")]
        public void EnterLoginCredentialsData(string userName, string password)
        {

            lp = new LoginPageObjects(driver);
            lp.SendEmail(userName);
            lp.SendPassword(password);
            lp.ClickOnLoginButton();
        }

        [Then("verify the login functionality error messages")]
        public void LoginFunctioanlityErrorMessage()
        {

        }
    }
}
