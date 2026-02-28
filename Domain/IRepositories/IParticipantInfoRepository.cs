using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface IParticipantInfoRepository
    {
        List<ParticipantInfo> GetAll();
        ParticipantInfo GetById(int id);
        ParticipantInfo Save(ParticipantInfo participant);
        ParticipantInfo Update(ParticipantInfo participant);
        void Delete(ParticipantInfo participant);
        List<ParticipantInfo> GetByTourRequestId(int tourRequestId);
        List<ParticipantInfo> GetByComplexTourPartId(int complexTourPartId);
        List<ParticipantInfo> GetByIds(List<int> ids);
    }
}