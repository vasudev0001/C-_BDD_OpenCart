using BDDOpenCart.CommonsFolder;
using Microsoft.VisualBasic;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V136.DOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.PageObjects
{
    internal class AccounRegisterPageObjects: Utils
    {
        IWebDriver driver;

        public AccounRegisterPageObjects(IWebDriver driver):base(driver) 
        {
            this.driver = driver;
        }

        private By firstName_loc = By.Id("input-firstname");
        private By lastName_loc = By.Id("input-lastname");
        private By emailField_loc = By.Id("input-email");
        private By passwordField_loc = By.Id("input-password");

        private By privacyPolicy_Btn_loc = By.XPath("//div[@class='form-check form-switch form-switch-lg form-check-reverse form-check-inline']/input[@class='form-check-input']");
        private By continueBtn_loc = By.XPath("//button[text()='Continue']");


        // ----- Error message -----
        private By privacyPolicyErrorMessage_loc = By.XPath("//dirv[@class='alert alert-danger alert-dismissible']");
        private By FirstNameErrorMessage_loc = By.XPath("//div[@id='error-firstname']");
        private By LastNameErrorMessage_loc = By.XPath("//div[@id='error-lastname']");
        private By emailErrorMessage_loc = By.XPath("//div[@id='error-lastname']");
        private By passwordErrorMessage_loc = By.XPath("//div[@id='error-password']");


        public void EnterFirstName(string firstName)
        {
            EnterText(firstName_loc, firstName,"First Name");
        }

        public void EnterLastName(string lastName) {

            EnterText(lastName_loc, lastName, "Last Name");
        }

        public void EnterEmail(string email)
        {
            EnterText(emailField_loc, email, "Email field");
        }

        public void EnterPassword(string password)
        {
            EnterText(passwordField_loc, password, "Password field");
        }

        public void ClickOnPrivacyPolicyButton()
        {
            IWebElement ele = driver.FindElement(privacyPolicy_Btn_loc);
            EnsureElementFullyVisible(driver, ele);
            clickOnElement("Privacy policy button",privacyPolicy_Btn_loc);
        }

       public void ClickOnContinueButton()
        {
            clickOnElement("continue button",continueBtn_loc);
        } 

        // ------ Error message ------

        public string GetPrivacyPolicyErrorMessage()
        {
           
            string msg = "";
            try
            {
                msg = GetText(privacyPolicyErrorMessage_loc, "Privacy policy button");
            }
            catch (Exception ex) 
            { }
            return msg;
        }

        public string GetFirstNameErrorMessage()
        {
            string msg="";
            try
            {
               msg = GetText(FirstNameErrorMessage_loc, "First name field Error message");
            }
            catch (Exception ex)
            { 
            }
            return msg;
        }

        public string GetLastNameErrorMessage()
        {
            
            string msg = "";
            try
            {
                msg= GetText(LastNameErrorMessage_loc, "Last name field Error message");
            }
            catch (Exception ex)
            { }
            return msg;
        }

        public string GetEmailFieldErrorMessage()
        {
            
            string msg = "";
            try
            {
                msg = GetText(emailErrorMessage_loc, "Email field error message");
            }
            catch (Exception ex)
            { }
            return msg;
        }

        public string GetPasswordFieldErrorMessage()
        {
            
            string msg = "";
            try
            {
                msg = GetText(passwordErrorMessage_loc, "Password field error message");
            }
            catch (Exception ex)
            { }
            return msg;
        }
    
    }
}
