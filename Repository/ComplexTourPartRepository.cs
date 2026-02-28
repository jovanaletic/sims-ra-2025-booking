using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using BookingApp.Serializer;
using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;
using System.Windows;

namespace BookingApp.Repository
{
    public class ComplexTourPartRepository : IComplexTourPartRepository
    {
        private const string FilePath = "../../../Resources/Data/complex_tour_parts.csv";
        private readonly Serializer<ComplexTourPart> _serializer;
        private List<ComplexTourPart> _complexTourParts;

        public ComplexTourPartRepository()
        {
            _serializer = new Serializer<ComplexTourPart>();
            LoadFromCsv();
        }

      
        public void Refresh()
        {
            LoadFromCsv();
        }

        private void LoadFromCsv()
        {
            try
            {
               
                _complexTourParts = _serializer.FromCSV(FilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju CSV fajla: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                _complexTourParts = new List<ComplexTourPart>();
            }
        }

        public List<ComplexTourPart> GetAll()
        {
            return _complexTourParts;
        }

        public ComplexTourPart GetById(int id)
        {
            return _complexTourParts.FirstOrDefault(x => x.Id == id);
        }

        public ComplexTourPart Save(ComplexTourPart complexTourPart)
        {
          
            if (complexTourPart.Id == 0)
            {
                complexTourPart.Id = NextId();
                _complexTourParts.Add(complexTourPart);
                _serializer.ToCSV(FilePath, _complexTourParts);
            }
            else
            {
                return Update(complexTourPart);
            }

            return complexTourPart;
        }

        public ComplexTourPart Update(ComplexTourPart complexTourPart)
        {
            // Prvo refresh
            LoadFromCsv();

            var current = GetById(complexTourPart.Id);
            if (current == null) return null;

            int index = _complexTourParts.IndexOf(current);
            if (index < 0) return null;

            _complexTourParts[index] = complexTourPart;
            _serializer.ToCSV(FilePath, _complexTourParts);

            // Refresh ponovo posle upisa
            LoadFromCsv();

            return complexTourPart;
        }

        public void Delete(ComplexTourPart complexTourPart)
        {
            _complexTourParts.Remove(complexTourPart);
            _serializer.ToCSV(FilePath, _complexTourParts);
        }

        public List<ComplexTourPart> GetByComplexTourRequestId(int complexTourRequestId)
        {
            return _complexTourParts.Where(x => x.ComplexTourRequestId == complexTourRequestId).ToList();
        }

        public List<ComplexTourPart> GetByLocationId(int locationId)
        {
            return _complexTourParts.Where(x => x.LocationId == locationId).ToList();
        }

        public List<ComplexTourPart> GetByGuideId(int guideId)
        {
            return _complexTourParts.Where(x => x.GuideId == guideId).ToList();
        }

        public List<ComplexTourPart> GetByStatus(ComplexTourPart.TourPartStatus status)
        {
            return _complexTourParts.Where(x => x.Status == status).ToList();
        }

    
        public List<ComplexTourPart> GetPendingParts()
        {
            return GetByStatus(ComplexTourPart.TourPartStatus.Pending);
        }

        public List<ComplexTourPart> GetPartsForGuide(int guideId, DateTime startDate, DateTime endDate)
        {
            return _complexTourParts.Where(x =>
                x.GuideId == guideId &&
                x.ScheduledDate.HasValue &&
                x.ScheduledDate.Value >= startDate &&
                x.ScheduledDate.Value <= endDate).ToList();
        }

        public List<ComplexTourPart> GetAvailablePartsForGuide(int guideId)
        {
            
            return _complexTourParts.Where(x =>
                x.Status == ComplexTourPart.TourPartStatus.Pending &&
                x.GuideId == null).ToList();
        }

        public void UpdateStatus(int id, ComplexTourPart.TourPartStatus status)
        {
            var part = GetById(id);
            if (part != null)
            {
                part.Status = status;
                Update(part);
            }
        }

        public void AssignGuide(int id, int guideId, DateTime scheduledDate)
        {
            // Prvo učitaj najnovije podatke
            LoadFromCsv();

            var part = GetById(id);
            if (part != null)
            {
                part.GuideId = guideId;
                part.Guide = new User { Id = guideId };
                part.ScheduledDate = scheduledDate;
                part.Status = ComplexTourPart.TourPartStatus.Accepted;

                // Direktno upisi u listu umesto pozivanja Update
                var index = _complexTourParts.FindIndex(p => p.Id == id);
                if (index >= 0)
                {
                    _complexTourParts[index] = part;
                }

                // Sačuvaj odmah
                _serializer.ToCSV(FilePath, _complexTourParts);

                // Ponovo učitaj da bi drugi korisnici videli promene
                LoadFromCsv();
            }
        }
        public List<ComplexTourPart> GetConflictingParts(int complexTourRequestId, DateTime startDate, DateTime endDate)
        {
            
            return _complexTourParts.Where(x =>
                x.ComplexTourRequestId == complexTourRequestId &&
                x.ScheduledDate.HasValue &&
                x.ScheduledDate.Value >= startDate &&
                x.ScheduledDate.Value <= endDate).ToList();
        }

        private int NextId()
        {
            return _complexTourParts.Count == 0 ? 1 : _complexTourParts.Max(x => x.Id) + 1;
        }
    }
}