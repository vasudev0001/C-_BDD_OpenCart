using BDDOpenCart.Hooks;
using BDDOpenCart.PageObjects;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.StepDefinitions
{
    [Binding]
    internal class AccountRegistrationStepDefinition
    {
        IWebDriver driver;

        private AccounRegisterPageObjects arp;

        public AccountRegistrationStepDefinition()
        {
           driver = TestBase.GetDriver();
        }


        [Given("the user is on the account registration page")]
        public void NavigateToAccountRegistrationPage()
        {
            HeaderOptions hp = new HeaderOptions(driver);
            hp.ClickOnAccountButton();
            hp.ClickOnRegisterButton();

        }

        [When(@"user Enter ""(.*)"" ""(.*)"" ""(.*)"" ""(.*)""")]
        public void FillAccountRegistrationForm(string firstName, string lastName, string Email, string password)
        {
            arp = new AccounRegisterPageObjects(driver);
            arp.EnterFirstName(firstName);
            arp.EnterLastName(lastName);
            arp.EnterEmail(Email);
            arp.EnterPassword(password);
        }

        [When("click on the privacy policy button")]
        public void ClickOnPrivacyBtn()
        {
            arp.ClickOnPrivacyPolicyButton();
        }

        [When("click on the continue button")]
        public void ClickOnContinueBtn()
        {
            arp.ClickOnContinueButton();
        }

        [Then("if any field is empty it should display the error messages \"(.*)\", \"(.*)\", \"(.*)\", \"(.*)\"")]
        public void VerifyFieldsErrorMessage(string firstNameErrMsg, string lastNameErrMsg, string emailErrMsg, string passwordErrMsg)
        {
            
            arp.GetFirstNameErrorMessage();
            arp.GetLastNameErrorMessage();
            arp.GetEmailFieldErrorMessage();
            arp.GetPasswordFieldErrorMessage();
        }

        [Then(@"validate the account registration (.*)")]
        public void ThenValidateTheAccountRegistration(string result)
        {
            Console.WriteLine(result);
            
        }

    }
}
