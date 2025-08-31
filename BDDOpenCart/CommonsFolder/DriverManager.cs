using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.CommonsFolder
{
    internal class DriverManager
    {

        public static IWebDriver Instance { get; private set; }

        public static void InstantiateBrowser(string browser)
        {
            switch (browser)
            {
                case "Chrome":
                    ChromeOptions options = new ChromeOptions();
                    options.AddArgument("user-data-dir=C:\\Temp\\NewProfile");
                    options.AddArgument("--disable-infobars");
                    options.AddArgument("--incognito");
                    options.AddUserProfilePreference("credentials_enable_service", false);
                    options.AddUserProfilePreference("profile.password_manager_enabled", false);

                    Instance = new ChromeDriver(options);
                    break;
                case "firefox":
                    Instance = new FirefoxDriver();
                    break;
                default:
                    Instance = new ChromeDriver();
                    break;
            } 
            Instance.Manage().Window.Maximize();
        }

        public static void CloseBrowser() => Instance.Close();

    }
}
