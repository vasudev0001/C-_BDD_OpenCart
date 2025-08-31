using BDDOpenCart.Hooks;
using BDDOpenCart.StepDefinitions;
using NUnit.Framework;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.CommonsFolder
{
    [TestFixture]
    internal class LoginFeatureExecution : NunitBaseClass
    {
        [Test, TestCaseSource(typeof(LoginFeatureRunner), nameof(LoginFeatureRunner.JsonData))]
        public void ExecuteLoginFeature(Dictionary<string, string> data)
        {
            LoginFunctionality testRunner  =  new LoginFunctionality();

            string username = data["user name"];
            string password = data["password"];
            testRunner.NavigatingToTheLoginPage();
            testRunner.EnterLoginCredentialsData(username,password);
            testRunner.LoginFunctioanlityErrorMessage();
        }
    }
}
