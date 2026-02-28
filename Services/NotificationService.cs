using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class NotificationService
    {
        private readonly GuestRatingService _guestRatingService;
        private readonly ForumService _forumService;
        private readonly AccommodationService _accommodationService;

        public NotificationService(GuestRatingService guestRatingService, ForumService forumService, AccommodationService accommodationService)
        {
            _guestRatingService = guestRatingService;
            _forumService = forumService;
            _accommodationService = accommodationService;
        }

        public List<NotificationDTO> GetNotificationsForOwner(UserDTO owner)
        {
            var notifications = new List<NotificationDTO>();

            // Dodaj obaveštenja za ocenjivanje gostiju
            AddRatingNotifications(notifications, owner);

            // Dodaj obaveštenja za nove forume
            AddForumNotifications(notifications, owner);

            // Dodaj obaveštenja za otkazane rezervacije
            AddCancellationNotifications(notifications, owner);

            // Sortira po datumu - najnovije prvo
            return notifications.OrderByDescending(n => n.Date).ToList();
        }

        private void AddRatingNotifications(List<NotificationDTO> notifications, UserDTO owner)
        {
            var pendingRatings = _guestRatingService.GetPendingRatings(owner);

            foreach (var reservation in pendingRatings)
            {
                if (!reservation.EndDate.HasValue)
                    continue;

                var daysSinceEnd = (DateTime.Now - reservation.EndDate.Value).Days;

                var notification = new NotificationDTO
                {
                    Id = reservation.Id,
                    Title = "Podsetnik za ocenjivanje",
                    Message = $"Gost {reservation.Guest.Username} čeka vašu ocenu već {daysSinceEnd} dana. Imate još {5 - daysSinceEnd} dana da ocenite gosta.",
                    Date = DateTime.Now,
                    IsRead = false,
                    Type = "RATING_REMINDER",
                    RelatedReservation = reservation
                };
                notifications.Add(notification);
            }
        }

        private void AddForumNotifications(List<NotificationDTO> notifications, UserDTO owner)
        {
            var ownerAccommodations = _accommodationService.GetAccommodationsByOwner(owner);
            var ownerLocations = ownerAccommodations.Select(a => a.Location.Id).Distinct().ToList();

            var allForums = _forumService.GetAllForums();
            var relevantForums = allForums.Where(f => ownerLocations.Contains(f.Location.Id)).ToList();

            foreach (var forum in relevantForums)
            {
                var daysSinceCreated = (DateTime.Now - forum.CreationTime).Days;

                if (daysSinceCreated <= 7)
                {
                    var notification = new NotificationDTO
                    {
                        Id = forum.Id + 10000,
                        Title = "Novi forum na vašoj lokaciji",
                        Message = $"Otvoren je novi forum '{forum.Title}' za lokaciju {forum.Location.City}, {forum.Location.Country}. Možete ostaviti komentar kao vlasnik smeštaja.",
                        Date = forum.CreationTime,
                        IsRead = false,
                        Type = "NEW_FORUM",
                        RelatedForum = forum
                    };
                    notifications.Add(notification);
                }
            }
        }

        private void AddCancellationNotifications(List<NotificationDTO> notifications, UserDTO owner)
        {
            // Uzmi obaveštenja o otkazivanju iz statičke liste
            var cancellations = CancellationNotificationCache.GetNotificationsForOwner(owner.Id);

            foreach (var cancellation in cancellations)
            {
                notifications.Add(cancellation);
            }
        }

        public int GetUnreadNotificationCount(UserDTO owner)
        {
            return GetNotificationsForOwner(owner).Count(n => !n.IsRead);
        }

        public void MarkAsRead(int notificationId)
        {
            // Označava obaveštenje kao pročitano u cache-u
            CancellationNotificationCache.MarkAsRead(notificationId);
        }
    }

    public class NotificationDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }
        public string Type { get; set; }
        public AccommodationReservationDTO RelatedReservation { get; set; }
        public ForumDTO RelatedForum { get; set; }
    }

    /// <summary>
    /// Statička klasa za čuvanje obaveštenja o otkazivanju rezervacija
    /// </summary>
    public static class CancellationNotificationCache
    {
        private static List<NotificationDTO> _cancellationNotifications = new List<NotificationDTO>();
        private static int _nextId = 20000; // Offset da ne bude kolizija sa ostalim ID-jevima

        /// <summary>
        /// Dodaje obaveštenje o otkazivanju rezervacije
        /// </summary>
        public static void AddCancellationNotification(AccommodationReservationDTO reservation, string cancellationReason)
        {
            if (reservation?.Accommodation?.Owner == null) return;

            string message = $"Gost {reservation.Guest.Username} je otkazao rezervaciju u smeštaju '{reservation.Accommodation.Name}' " +
                           $"za period od {reservation.StartDate:dd.MM.yyyy} do {reservation.EndDate:dd.MM.yyyy}.";

            if (!string.IsNullOrWhiteSpace(cancellationReason))
            {
                message += $"\n\nRazlog otkazivanja: {cancellationReason}";
            }

            message += $"\n\nSmeštaj je sada ponovo dostupan u ovom periodu.";

            var notification = new NotificationDTO
            {
                Id = _nextId++,
                Title = "Rezervacija otkazana",
                Message = message,
                Date = DateTime.Now,
                IsRead = false,
                Type = "CANCELLATION",
                RelatedReservation = reservation
            };

            _cancellationNotifications.Add(notification);
        }

        /// <summary>
        /// Vraća obaveštenja o otkazivanju za vlasnika
        /// </summary>
        public static List<NotificationDTO> GetNotificationsForOwner(int ownerId)
        {
            return _cancellationNotifications
                .Where(n => n.RelatedReservation?.Accommodation?.Owner?.Id == ownerId)
                .OrderByDescending(n => n.Date)
                .ToList();
        }

        /// <summary>
        /// Označava obaveštenje kao pročitano
        /// </summary>
        public static void MarkAsRead(int notificationId)
        {
            var notification = _cancellationNotifications.FirstOrDefault(n => n.Id == notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
            }
        }
    }
}