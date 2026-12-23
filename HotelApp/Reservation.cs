using System;

namespace HotelApp
{
    public enum RoomType
    {
        Standard,
        Deluxe,
        Suite
    }

    public class Room
    {
        public string RoomNumber { get; set; } = "";
        public RoomType Type { get; set; }
        public int Floor { get; set; }
    }

    public class Reservation
    {
        public string GuestName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public RoomType Type { get; set; }
        public DateTime CheckIn { get; set; }
        public int Nights { get; set; }
        public bool IsVip { get; set; }
        public string Notes { get; set; } = "";

        public DateTime CheckOut => CheckIn.Date.AddDays(Nights);
        public int Floor => int.Parse(RoomNumber) / 100;
    }
}

