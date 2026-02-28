using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;
using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repository
{
    public class ParticipantInfoRepository : IParticipantInfoRepository
    {
        private const string FilePath = "../../../Resources/Data/participantInfos.csv";
        private readonly Serializer<ParticipantInfo> _serializer;
        private List<ParticipantInfo> _participants;

        public ParticipantInfoRepository()
        {
            _serializer = new Serializer<ParticipantInfo>();
            try
            {
                _participants = _serializer.FromCSV(FilePath);
            }
            catch (Exception)
            {
                _participants = new List<ParticipantInfo>();
            }
        }

        public List<ParticipantInfo> GetAll()
        {
            try
            {
                return _serializer.FromCSV(FilePath);
            }
            catch (Exception)
            {
                return new List<ParticipantInfo>();
            }
        }

        public ParticipantInfo GetById(int id)
        {
            _participants = _serializer.FromCSV(FilePath);
            return _participants.FirstOrDefault(p => p.Id == id);
        }

        public ParticipantInfo Save(ParticipantInfo participant)
        {
            _participants = _serializer.FromCSV(FilePath);
            participant.Id = NextId();
            _participants.Add(participant);
            _serializer.ToCSV(FilePath, _participants);
            return participant;
        }

        public ParticipantInfo Update(ParticipantInfo participant)
        {
            _participants = _serializer.FromCSV(FilePath);
            var existing = _participants.FirstOrDefault(p => p.Id == participant.Id);
            if (existing != null)
            {
                int index = _participants.IndexOf(existing);
                _participants[index] = participant;
                _serializer.ToCSV(FilePath, _participants);
            }
            return participant;
        }

        public void Delete(ParticipantInfo participant)
        {
            _participants = _serializer.FromCSV(FilePath);
            var existing = _participants.FirstOrDefault(p => p.Id == participant.Id);
            if (existing != null)
            {
                _participants.Remove(existing);
                _serializer.ToCSV(FilePath, _participants);
            }
        }

        public List<ParticipantInfo> GetByTourRequestId(int tourRequestId)
        {
            _participants = _serializer.FromCSV(FilePath);
            return _participants.Where(p => p.TourRequestId == tourRequestId).ToList();
        }

        public List<ParticipantInfo> GetByComplexTourPartId(int complexTourPartId)
        {

            _participants = _serializer.FromCSV(FilePath);
            return _participants.Where(p => p.TourRequestId == complexTourPartId).ToList();
        }

        public List<ParticipantInfo> GetByIds(List<int> ids)
        {
            if (ids == null || !ids.Any())
                return new List<ParticipantInfo>();

            _participants = _serializer.FromCSV(FilePath);
            return _participants.Where(p => ids.Contains(p.Id)).ToList();
        }

        private int NextId()
        {
            _participants = _serializer.FromCSV(FilePath);
            return _participants.Count == 0 ? 1 : _participants.Max(p => p.Id) + 1;
        }
    }
}