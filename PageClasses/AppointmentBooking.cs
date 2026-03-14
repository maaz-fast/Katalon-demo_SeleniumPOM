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
    public class AppointmentBooking : BaseClass
    {
        public void MakeAppointment()
        {

            var jsonData = JObject.Parse(File.ReadAllText(@"C:\Users\Muhammad Maaz\source\repos\Katalon-demo_SeleniumPOM\Katalon-demo_SeleniumPOM\Data.json"));
            string facility = jsonData["facility"].ToString();
            string visitDate = jsonData["visitDate"].ToString();
            string comment = jsonData["comment"].ToString();
            string appointmentConfirmation = jsonData["appointmentConfirmation"].ToString();

            chromeDriver.FindElement(By.Id(LocatorClass.FacilityDropdown)).SendKeys(facility);
            chromeDriver.FindElement(By.XPath(LocatorClass.HospitalReadmission)).Click();
            chromeDriver.FindElement(By.XPath(LocatorClass.MedicaidOption)).Click();
            chromeDriver.FindElement(By.Id(LocatorClass.VisitDateInput)).SendKeys(visitDate);
            chromeDriver.FindElement(By.XPath(LocatorClass.VisitDateDay)).Click();
            chromeDriver.FindElement(By.Id(LocatorClass.CommentBox)).SendKeys(comment);
            chromeDriver.FindElement(By.Id(LocatorClass.BookAppointmentBtn)).Click();

            var actualText = chromeDriver.FindElement(By.XPath(LocatorClass.AppointmentConfirmationHeader)).Text;
            Assert.That(actualText, Is.EqualTo(appointmentConfirmation));
        }

    }
}
