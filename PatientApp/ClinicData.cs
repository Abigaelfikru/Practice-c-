using System;
using System.Collections.Generic;

namespace PatientApp
{
    public static class ClinicData
    {
        public static List<Appointment> Appointments { get; } = new List<Appointment>
        {
            new Appointment
            {
                PatientName = "Abebe Kebede",
                Phone = "0911234567",
                Doctor = "Dr. Selamawit (General)",
                Date = DateTime.Today,
                TimeSlot = "08:30",
                CallDone = false
            },
            new Appointment
            {
                PatientName = "Tigist Haile",
                Phone = "0922345678",
                Doctor = "Dr. Dawit (Pediatrics)",
                Date = DateTime.Today,
                TimeSlot = "09:30",
                CallDone = true
            },
            new Appointment
            {
                PatientName = "Mekdes Tadesse",
                Phone = "0933456789",
                Doctor = "Dr. Hana (Dermatology)",
                Date = DateTime.Today,
                TimeSlot = "11:00",
                CallDone = false
            },
            new Appointment
            {
                PatientName = "Yohannes Alemu",
                Phone = "0944567890",
                Doctor = "Dr. Biruk (Dental)",
                Date = DateTime.Today,
                TimeSlot = "14:00",
                CallDone = false
            },
            new Appointment
            {
                PatientName = "Bethlehem Girma",
                Phone = "0955678901",
                Doctor = "Dr. Meron (ENT)",
                Date = DateTime.Today,
                TimeSlot = "15:30",
                CallDone = false
            }
        };
    }
}
