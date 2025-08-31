using BDDOpenCart.CommonsFolder;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.PageObjects
{
    internal class HeaderOptions : Utils
    {
        private By contactNumber_loc = By.XPath("//i[@class='fa-solid fa-phone']/parent::a/following-sibling::span[@class='d-none d-md-inline']");
        private By myAccount_loc = By.XPath("//span[text()='My Account']");
        private By wishList_loc = By.XPath("//i[@class='fa-solid fa-heart']/following-sibling::span[contains(text(),'Wish List')]");
        private By shopingCart_loc = By.XPath("//a[@title='Shopping Cart']/child::span");
        private By checkOut_loc = By.XPath("//a[@title='Checkout']/child::span");

        private By loginButton_loc = By.XPath("//ul[@class='dropdown-menu dropdown-menu-right show']//a[text()='Login']");
        private By registerButton_loc = By.XPath("//ul[@class='dropdown-menu dropdown-menu-right show']//a[text()='Register']");

        private By desktopDropMenu_loc = By.XPath("//a[text()='Desktops']");
        private By laptops_NoteBooks_loc = By.XPath("//a[text()='Laptops & Notebooks']");
        private By components_loc = By.XPath("//a[text()='Components']");
        private By tablets_loc = By.XPath("//a[text()='Tablets']");
        private By software_loc = By.XPath("//a[text()='Software']");
        private By phones_pads_loc = By.XPath("//a[text()='Phones & PDAs']");
        private By camera_loc = By.XPath("Cameras");
        private By mp3Players_loc = By.XPath("//a[text()='MP3 Players']");


        IWebDriver driver;

        public HeaderOptions(IWebDriver driver) : base(driver)
        {
            this.driver = driver;
        }

        public void ClickOnAccountButton()
        {
            clickOnElement("Account button", myAccount_loc);
        }

        public void ClickOnRegisterButton()
        {
            clickOnElement("Register option: ", registerButton_loc);
        }

        public void ClickOnLoginButton()
        {
            WaitUntilElementToBeClickable(loginButton_loc, 5);
            clickOnElement("Login button", loginButton_loc);
        }

        public string GetLoginPageTitle()
        {
            return driver.Title;
        }
    }
}
