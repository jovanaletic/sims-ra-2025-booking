using BookingApp.Serializer;
using System;

namespace BookingApp.Domain.Model
{

    public enum UserRole { Vlasnik, Gost, Vodic, Turista }
    public class User : ISerializable
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }

        public User() { }

        public User(string username, string password, UserRole role)
        {
            Username = username;
            Password = password;
            Role = role;
        }

        public string[] ToCSV()
        {
            string[] csvValues = { Id.ToString(), Username, Password, Role.ToString() };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Username = values[1];
            Password = values[2];
            if (values[3] == "Vlasnik")
                Role = UserRole.Vlasnik;
            else if (values[3] == "Gost")
                Role = UserRole.Gost;
            else if (values[3] == "Vodic")
                Role = UserRole.Vodic;
            else
                Role = UserRole.Turista;
        }
    }
}
