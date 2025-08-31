using BDDOpenCart.CommonsFolder;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.PageObjects
{
    internal class LoginPageObjects : Utils
    {
        private By loginPageHeader_loc = By.XPath("//form[@id='form-login']/h2");
        private By subHeading_loc = By.XPath("//form[@id='form-login']/p/strong");
        private By emailLabel_loc = By.XPath("//label[@class='col-form-label' and @for='input-email']");
        private By passwordLabel_loc = By.XPath("//label[@class='col-form-label' and @for='input-password']");
        private By emailField_loc = By.XPath("//input[@id='input-email']");
        private By passwordField_loc = By.XPath("//input[@id='input-password']");
        private By loginButton_loc = By.XPath("//button[text()='Login']");
        private By loginErrorMessage_loc = By.XPath("//dirv[@class='alert alert-danger alert-dismissible']");

        private By registerButton_loc = By.XPath("//div[@class='text-end']/a[@class='btn btn-primary']");


        IWebDriver driver;
        public LoginPageObjects(IWebDriver driver) : base(driver)
        {
            this.driver = driver;
        }

        public string GetLoginFormHeading()
        {
            WaitUntilElementDisplayed(loginPageHeader_loc, 5);
            return GetText(loginPageHeader_loc, "Login form heading");
        }

        public string GetLoginFormSubHeading()
        {
            return GetText(subHeading_loc, "Login Form sub heading");
        }

        public void SendEmail(string email)
        {
            EnterText(emailField_loc, email, "Email");
        }

        public void SendPassword(string password)
        {
            EnterText(passwordField_loc, password, "Password");
        }

        public void ClickOnLoginButton()
        {
            clickOnElement("Login button", loginButton_loc);
        }

        public string GetLoginErroMessage()
        {
            string errorMessage = "";
            try
            {
                WaitUntilElementDisplayed(loginErrorMessage_loc, 5);
                errorMessage = GetText(loginErrorMessage_loc, "Login Error message");
            }
            catch (Exception ex)
            {

            }
            return errorMessage;
        }
    }
}
