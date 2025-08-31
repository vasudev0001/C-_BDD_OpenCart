using BDDOpenCart.CommonsFolder;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.Hooks
{
    [Binding]
    internal class TestBase
    {
        private static  IWebDriver? driver;

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            ExtentReportsGenerator.ExtentReporterGenerator();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            ExtentReportsGenerator.reports!.Flush();
        }


        [BeforeScenario]
        public void LaunchApplication()
        {
            DriverManager.InstantiateBrowser("chrome");
            driver = DriverManager.Instance;
            driver.Navigate().GoToUrl("http://localhost/opencart/upload/");
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            ExtentReportsGenerator.GetInstance().CreateTest();
        }

        [AfterScenario]
        public void TearDown()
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

            Thread.Sleep(2000);
            driver?.Close();
        }

        public static IWebDriver? GetDriver()
        {
            return driver;
        }
    }
}
