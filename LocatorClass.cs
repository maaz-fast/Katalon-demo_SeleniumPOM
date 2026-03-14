using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace katalon_demo_Selenium.Locators
{
    public static class LocatorClass
    {
        // Home Page
        public const string MakeAppointmentBtn = "btn-make-appointment";

        // Login Page
        public const string UsernameField = "txt-username";
        public const string PasswordField = "txt-password";
        public const string LoginBtn = "btn-login";
        public const string LoginErrorMsg = "//p[@class='lead text-danger']";

        // Make Appointment Page
        public const string MakeAppointmentHeader = "//h2[normalize-space()='Make Appointment']";
        public const string FacilityDropdown = "combo_facility";
        public const string HospitalReadmission = "//label[@for='chk_hospotal_readmission']";
        public const string MedicaidOption = "//label[normalize-space()='Medicaid']";
        public const string VisitDateInput = "txt_visit_date";
        public const string VisitDateDay = "//td[@class='day' and text()='20']";
        public const string CommentBox = "txt_comment";
        public const string BookAppointmentBtn = "btn-book-appointment";

        // Confirmation Page
        public const string AppointmentConfirmationHeader = "//h2[normalize-space()='Appointment Confirmation']";
    }
}
