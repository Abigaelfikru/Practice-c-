using System;

namespace PatientApp
{
    public class Appointment
    {
        public string PatientName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Doctor { get; set; } = "";
        public DateTime Date { get; set; }
        public string TimeSlot { get; set; } = "";
        public bool CallDone { get; set; }
    }
}
