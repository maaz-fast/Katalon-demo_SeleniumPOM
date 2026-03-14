using Katalon_demo_SeleniumPOM.PageClasses;

namespace Katalon_demo_SeleniumPOM.TestClass
{
    public class Tests
    {
        [SetUp]
        public void SetUp() { }

        [Test]
        public void ValidLogin()
        {
            LoginPage loginPage = new LoginPage();
            loginPage.DriverConfigure();
            loginPage.OpenBrowserAndURL();
            loginPage.ValidLogin();
            loginPage.CloseBrowser();
        }
        [Test]
        public void InvalidLogin()
        {
            LoginPage loginPage = new LoginPage();
            loginPage.DriverConfigure();
            loginPage.OpenBrowserAndURL();
            loginPage.InvalidLogin();
            loginPage.CloseBrowser();
        }
        [Test]
        public void EmptyLogin()
        {
            LoginPage loginPage = new LoginPage();
            loginPage.DriverConfigure();
            loginPage.OpenBrowserAndURL();
            loginPage.EmptyLogin();
            loginPage.CloseBrowser();
        }
        [Test]
        public void MakeAppointment()
        {
            LoginPage loginPage = new LoginPage();
            AppointmentBooking appointmentBooking = new AppointmentBooking();
            loginPage.DriverConfigure();
            loginPage.OpenBrowserAndURL();
            loginPage.ValidLogin();
            appointmentBooking.MakeAppointment();
            loginPage.CloseBrowser();
        }
      
    }
}
