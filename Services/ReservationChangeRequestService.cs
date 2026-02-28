using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class ReservationChangeRequestService
    {
        private readonly IReservationChangeRequestRepository _repository;

        public ReservationChangeRequestService(IReservationChangeRequestRepository repository)
        {
            _repository = repository;
        }

        public List<ReservationChangeRequestDTO> GetAll()
        {
            return _repository.GetAll()
                .Select(r => new ReservationChangeRequestDTO(r))
                .ToList();
        }

        public ReservationChangeRequestDTO GetById(int id)
        {
            var request = _repository.GetById(id);
            return request != null ? new ReservationChangeRequestDTO(request) : null;
        }

        public ReservationChangeRequestDTO Save(ReservationChangeRequestDTO dto)
        {
            var domainRequest = dto.ToReservationChangeRequest();
            var saved = _repository.Save(domainRequest);
            return new ReservationChangeRequestDTO(saved);
        }

        public void Update(ReservationChangeRequestDTO dto)
        {
            var domainRequest = dto.ToReservationChangeRequest();
            _repository.Update(domainRequest);
        }
    }
}
 