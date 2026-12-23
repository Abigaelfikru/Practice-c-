using System;
using System.Collections.Generic;

namespace HotelApp
{
    public static class HotelData
    {
        public static List<Room> Rooms { get; } = new List<Room>();
        public static List<Reservation> Reservations { get; } = new List<Reservation>();

        static HotelData()
        {
            // Pre-build 20 rooms (Slide 21)
            for (int i = 101; i <= 112; i++)
                Rooms.Add(new Room { RoomNumber = i.ToString(), Type = RoomType.Standard, Floor = 1 });

            for (int i = 201; i <= 206; i++)
                Rooms.Add(new Room { RoomNumber = i.ToString(), Type = RoomType.Deluxe, Floor = 2 });

            for (int i = 301; i <= 302; i++)
                Rooms.Add(new Room { RoomNumber = i.ToString(), Type = RoomType.Suite, Floor = 3 });

            // Pre-load 5 sample records (4 checking out today, 1 active stay)
            Reservations.Add(new Reservation
            {
                GuestName = "Abebe Bekele",
                Phone = "0911234567",
                RoomNumber = "103",
                Type = RoomType.Standard,
                CheckIn = DateTime.Today.AddDays(-2),
                Nights = 2,
                IsVip = false,
                Notes = "—"
            });

            Reservations.Add(new Reservation
            {
                GuestName = "Sara Tadesse",
                Phone = "0912345678",
                RoomNumber = "205",
                Type = RoomType.Deluxe,
                CheckIn = DateTime.Today.AddDays(-6),
                Nights = 6,
                IsVip = true,
                Notes = "Late check-out 14:00"
            });

            Reservations.Add(new Reservation
            {
                GuestName = "Yonas Girma",
                Phone = "0913456789",
                RoomNumber = "301",
                Type = RoomType.Suite,
                CheckIn = DateTime.Today.AddDays(-3),
                Nights = 3,
                IsVip = true,
                Notes = "Honeymoon suite"
            });

            Reservations.Add(new Reservation
            {
                GuestName = "Hana Alemu",
                Phone = "0914567890",
                RoomNumber = "108",
                Type = RoomType.Standard,
                CheckIn = DateTime.Today.AddDays(-1),
                Nights = 1,
                IsVip = false,
                Notes = "—"
            });

            Reservations.Add(new Reservation
            {
                GuestName = "Dawit Mekonnen",
                Phone = "0915678901",
                RoomNumber = "101",
                Type = RoomType.Standard,
                CheckIn = DateTime.Today,
                Nights = 3,
                IsVip = false,
                Notes = "Airport pickup requested"
            });
        }
    }
}
