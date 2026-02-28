using BookingApp.Repository;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;

namespace BookingApp.Domain.Model
{
    public class AccommodationRating : ISerializable
    {
        public int Id { get; set; }
        public AccommodationReservation Reservation { get; set; }
        public int Cleanliness { get; set; }
        public int OwnerCorrectness { get; set; }
        public string Comment { get; set; }
        public List<Image> Images { get; set; }

        public AccommodationRating()
        {
            Images = new List<Image>();
        }

        public string[] ToCSV()
        {
            string imageIds = Images != null && Images.Count > 0
                ? string.Join(";", Images.ConvertAll(i => i.Id.ToString()))
                : "0";

            return new string[]
            {
                Id.ToString(),
                Reservation.Id.ToString(),
                Cleanliness.ToString(),
                OwnerCorrectness.ToString(),
                Comment,
                imageIds
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);

            var reservationRepo = new AccommodationReservationRepository();
            Reservation = reservationRepo.GetById(int.Parse(values[1]));

            Cleanliness = int.Parse(values[2]);
            OwnerCorrectness = int.Parse(values[3]);
            Comment = values[4];

            Images = new List<Image>();
            var imageRepo = new ImageRepository();

            foreach (var idStr in values[5].Split(';'))
            {
                if (int.TryParse(idStr, out int id))
                {
                    var img = imageRepo.GetById(id);
                    if (img != null)
                        Images.Add(img);
                }
            }
        }
    }
}
