using Newtonsoft.Json.Linq;
using OpenQA.Selenium.Chrome;
using System;
using System.IO;

namespace Katalon_demo_SeleniumPOM
{
    public class BaseClass
    {
        public static ChromeDriver chromeDriver;
        public void DriverConfigure()
        {

            chromeDriver = new ChromeDriver();
        }
        public void OpenBrowserAndURL()
        {
            var jsonData = JObject.Parse(File.ReadAllText(@"C:\Users\Muhammad Maaz\source\repos\Katalon-demo_SeleniumPOM\Katalon-demo_SeleniumPOM\Data.json"));
            string url = jsonData["baseUrl"].ToString();
            chromeDriver.Manage().Window.Maximize();
            chromeDriver.Navigate().GoToUrl(url);
        }

        public void CloseBrowser()
        {
            chromeDriver.Close();

        }
    }
}
