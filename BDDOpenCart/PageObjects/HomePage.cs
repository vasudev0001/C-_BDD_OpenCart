using BDDOpenCart.CommonsFolder;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.PageObjects
{
    internal class HomePage : Utils
    {
        private By homePageHeading_loc = By.XPath("//div[@id='content']/h2[text()='My Account']");

        private IWebDriver driver;

        public HomePage(IWebDriver driver) : base(driver)
        {
            this.driver = driver;
        }

        public string GetHomePageHeading()
        {
            string homePageHeadingMsg = "";
            try
            {
                homePageHeadingMsg = WaitUntilElementDisplayed(homePageHeading_loc, 5).Text;
            }
            catch (Exception ex)
            {

            }
            return homePageHeadingMsg;
        }

    }
}
