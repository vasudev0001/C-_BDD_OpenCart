using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.CommonsFolder
{
    internal class Utils
    {
        IWebDriver driver;

        public Utils(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void clickOnElement(string label, By loc)
        {
            try
            {
                driver.FindElement(loc).Click();
                Console.WriteLine(label + ": Click action performered");
                ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Info(label + ": Click action performered");
            }
            catch (Exception ex)
            {
                Console.WriteLine(label + ": Unable to perform Click action.");
                ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Fail(label + ": Click action performered");
                throw new Exception("Something went wrong!: " + ex);
            }
        }

        public IWebElement WaitUntilElementToBeClickable(By loc, int timeInSeconds)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeInSeconds));
            return wait.Until(driver =>
            {
                try
                {
                    var element = driver.FindElement(loc);
                    return (element.Displayed && element.Enabled) ? element : null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            });
        }

        public string GetText(By loc, string elementName)
        {
            string elementText;
            try
            {
                WaitUntilElementDisplayed(loc,4);
                elementText = driver.FindElement(loc).Text;
                Console.WriteLine($"Got text from element {elementName}: " + elementText);
                ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Info($"Got text from element {elementName}: " + elementText);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Fail($"Got an Exception while getting Text from element:  {elementName}: " + ex);
                throw new Exception("Something went wrong!: " + ex);
            }
            return elementText;
        }

        public void EnterText(By loc, string text, string fieldName)
        {
            try
            {
                driver.FindElement(loc).SendKeys(text);
                Console.WriteLine(fieldName + ": Entered value = " + text);
                ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Info(fieldName + ": Entered value = " + text);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Info(fieldName + ": Got an exception while Entering Text:  " + e);
                throw new Exception("Something went wrong!: " + e);
            }
        }

        public IWebElement WaitUntilElementDisplayed(By ElementLocator, int timeInSeconds)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeInSeconds));
            return wait.Until(ExpectedConditions.ElementIsVisible(ElementLocator));
        }

        public void AssertString(string expectedText, string actualText)
        {
            Assert.That(actualText, Is.EqualTo(expectedText));
            Console.WriteLine("Assertion passed. both actual and expected texts are same: " + actualText);
            ExtentReportsGenerator.GetInstance().GetExtentTestInstance().Info("Assertion passed. both actual and expected texts are same: " + actualText);
        }

        public void EnsureElementFullyVisible(IWebDriver driver, IWebElement element)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            // Step 1: Scroll the element into view
            js.ExecuteScript("arguments[0].scrollIntoView({block: 'nearest', inline: 'center'});", element);

            // Step 2: Wait for the element to be fully visible (within the viewport)
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));  // Adjust the wait time as needed

            wait.Until(d =>
            {
                bool isVisible = (bool)js.ExecuteScript(
                    "var rect = arguments[0].getBoundingClientRect();" +
                    "return (" +
                    "rect.top >= 0 && rect.bottom <= (window.innerHeight || document.documentElement.clientHeight)" +
                    ");",
                    element
                )!;
                return isVisible && element.Displayed;
            });

            // At this point, the element is fully visible and can be interacted with
            Console.WriteLine("Element is fully visible and ready for interaction.");
        }
    }
}
