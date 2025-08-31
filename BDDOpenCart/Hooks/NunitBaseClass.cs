using BDDOpenCart.CommonsFolder;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.Hooks
{
    
    internal class NunitBaseClass
    {
        [OneTimeSetUp]
        public void SetupReportForNUnit()
        {
            ExtentReportsGenerator.ExtentReporterGenerator();
        }

        [OneTimeTearDown]
        public void TearDownReportForNUnit()
        {
            ExtentReportsGenerator.reports!.Flush();
        }
       static IWebDriver? driver;
        [SetUp]
        public void LaunchBrowser()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--disable-infobars");
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);

            driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("http://localhost/opencart/upload/");
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            ExtentReportsGenerator.GetInstance().CreateTest();
        }

        [TearDown]
        public void CloseBrowser()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var message = TestContext.CurrentContext.Result.Message;

            switch (status)
            {
                case TestStatus.Passed:
                    ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Pass("Test Passed");
                    break;

                case TestStatus.Failed:
                    ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Fail("Test Failed: " + message);
                    break;

                case TestStatus.Skipped:
                    ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Skip("Test Skipped: " + message);
                    break;

                default:
                    ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Warning("Test had unknown result.");
                    break;
            }

            driver?.Close();
        }

        public static IWebDriver? GetWebDriver()
        {
            return driver;
        }

    }
}
