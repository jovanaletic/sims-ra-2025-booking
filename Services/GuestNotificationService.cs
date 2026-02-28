using BookingApp.Services.DTO;
using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class GuestNotificationService
    {
        private static List<GuestNotificationDTO> _notifications = new List<GuestNotificationDTO>();

        public static void AddNotification(int guestId, string message, DateTime dateTime)
        {
            var notification = new GuestNotificationDTO
            {
                Id = _notifications.Count + 1,
                GuestId = guestId,
                Message = message,
                DateTime = dateTime,
                IsRead = false
            };
            _notifications.Add(notification);
        }

        // Metoda za obaveštavanje o promeni statusa zahteva
        public static void NotifyRequestStatusChange(ReservationChangeRequestDTO request)
        {
            if (request?.Reservation?.Guest == null) return;

            string statusMessage = GetStatusMessage(request.Status);
            string message = $"Status vašeg zahteva za pomeranje rezervacije smeštaja '{request.Reservation.Accommodation.Name}' je promenjen na: {statusMessage}";

            if (!string.IsNullOrEmpty(request.OwnerComment))
            {
                message += $". Komentar vlasnika: {request.OwnerComment}";
            }

            AddNotification(request.Reservation.Guest.Id, message, DateTime.Now);
        }

        private static string GetStatusMessage(RequestStatus status)
        {
            return status switch
            {
                RequestStatus.PRIHVACENA => "ODOBREN",
                RequestStatus.ODBIJENA => "ODBIJEN",
                RequestStatus.U_PROCESU => "U PROCESU",
                _ => "NEPOZNAT"
            };
        }

        public static List<GuestNotificationDTO> GetNotificationsForGuest(int guestId)
        {
            return _notifications.Where(n => n.GuestId == guestId)
                                .OrderByDescending(n => n.DateTime)
                                .ToList();
        }

        public static void MarkAsRead(int notificationId)
        {
            var notification = _notifications.FirstOrDefault(n => n.Id == notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
            }
        }

        public static int GetUnreadCount(int guestId)
        {
            return _notifications.Count(n => n.GuestId == guestId && !n.IsRead);
        }
    }

    public class GuestNotificationDTO
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public string Message { get; set; }
        public DateTime DateTime { get; set; }
        public bool IsRead { get; set; }
    }
}