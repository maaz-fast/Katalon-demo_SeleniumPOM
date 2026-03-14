using katalon_demo_Selenium.Locators;
using Newtonsoft.Json.Linq;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Katalon_demo_SeleniumPOM.PageClasses
{
    public class LoginPage : BaseClass
    {
        public void ValidLogin()
        {
            var jsonData = JObject.Parse(File.ReadAllText(@"C:\Users\Muhammad Maaz\source\repos\Katalon-demo_SeleniumPOM\Katalon-demo_SeleniumPOM\Data.json"));
            string username = jsonData["validUsername"].ToString();
            string password = jsonData["validPassword"].ToString();
            string expectedHomePageTitle = jsonData["makeAppointmentHeader"].ToString();

            chromeDriver.FindElement(By.Id(LocatorClass.MakeAppointmentBtn)).Click();
            chromeDriver.FindElement(By.Id(LocatorClass.UsernameField)).SendKeys(username);
            chromeDriver.FindElement(By.Id(LocatorClass.PasswordField)).SendKeys(password);
            chromeDriver.FindElement(By.Id(LocatorClass.LoginBtn)).Click();

            var actualTitle = chromeDriver.FindElement(By.XPath(LocatorClass.MakeAppointmentHeader)).Text;
            Assert.That(actualTitle, Is.EqualTo(expectedHomePageTitle));
        }
        public void InvalidLogin()
        {
            var jsonData = JObject.Parse(File.ReadAllText(@"C:\Users\Muhammad Maaz\source\repos\Katalon-demo_SeleniumPOM\Katalon-demo_SeleniumPOM\Data.json"));
            string invalidUsername = jsonData["invalidUsername"].ToString();
            string invalidPassword = jsonData["invalidPassword"].ToString();
            string expectedErrorMsg = jsonData["loginFailedError"].ToString();

            chromeDriver.FindElement(By.Id(LocatorClass.MakeAppointmentBtn)).Click();
            chromeDriver.FindElement(By.Id(LocatorClass.UsernameField)).SendKeys(invalidUsername);
            chromeDriver.FindElement(By.Id(LocatorClass.PasswordField)).SendKeys(invalidPassword);
            chromeDriver.FindElement(By.Id(LocatorClass.LoginBtn)).Click();

            var actualErrorMsg = chromeDriver.FindElement(By.XPath(LocatorClass.LoginErrorMsg)).Text;
            Assert.That(actualErrorMsg, Is.EqualTo(expectedErrorMsg));
        }
        public void EmptyLogin()
        {
            var jsonData = JObject.Parse(File.ReadAllText(@"C:\Users\Muhammad Maaz\source\repos\Katalon-demo_SeleniumPOM\Katalon-demo_SeleniumPOM\Data.json"));
            string expectedErrorMsg = jsonData["loginFailedError"].ToString();

            chromeDriver.FindElement(By.Id(LocatorClass.MakeAppointmentBtn)).Click();
            chromeDriver.FindElement(By.Id(LocatorClass.LoginBtn)).Click();

            var actualErrorMsg = chromeDriver.FindElement(By.XPath(LocatorClass.LoginErrorMsg)).Text;
            Assert.That(actualErrorMsg, Is.EqualTo(expectedErrorMsg));
        }
    }
}
