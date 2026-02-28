using BookingApp.Domain.Model;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class ForumRepository
    {
        private const string FilePath = "../../../Resources/Data/forums.csv";
        private readonly Serializer<Forum> _serializer;
        private List<Forum> _forums;
        private readonly LocationRepository _locationRepository;
        private readonly UserRepository _userRepository;

        public ForumRepository()
        {
            _serializer = new Serializer<Forum>();
            _locationRepository = new LocationRepository();
            _userRepository = new UserRepository();
            _forums = _serializer.FromCSV(FilePath);
        }

        public List<Forum> GetAll()
        {
            _forums = _serializer.FromCSV(FilePath);
            foreach (var forum in _forums)
            {
                forum.Location = _locationRepository.GetById(forum.Location.Id);
                forum.Creator = _userRepository.GetById(forum.Creator.Id);
            }
            return _forums;
        }

        public Forum Save(Forum forum)
        {
            forum.Id = NextId();
            _forums = _serializer.FromCSV(FilePath);
            _forums.Add(forum);
            _serializer.ToCSV(FilePath, _forums);
            return forum;
        }

        public int NextId()
        {
            _forums = _serializer.FromCSV(FilePath);
            if (_forums.Count < 1)
            {
                return 1;
            }
            return _forums.Max(f => f.Id) + 1;
        }

        public void Delete(Forum forum)
        {
            _forums = _serializer.FromCSV(FilePath);
            Forum founded = _forums.Find(f => f.Id == forum.Id);
            _forums.Remove(founded);
            _serializer.ToCSV(FilePath, _forums);
        }

        public Forum Update(Forum forum)
        {
            _forums = _serializer.FromCSV(FilePath);
            Forum current = _forums.Find(f => f.Id == forum.Id);
            int index = _forums.IndexOf(current);
            _forums.Remove(current);
            _forums.Insert(index, forum);
            _serializer.ToCSV(FilePath, _forums);
            return forum;
        }

        public List<Forum> GetByUser(User user)
        {
            _forums = _serializer.FromCSV(FilePath);
            var userForums = _forums.FindAll(f => f.Creator.Id == user.Id);
            foreach (var forum in userForums)
            {
                forum.Location = _locationRepository.GetById(forum.Location.Id);
                forum.Creator = _userRepository.GetById(forum.Creator.Id);
            }
            return userForums;
        }

        public Forum GetById(int id)
        {
            _forums = _serializer.FromCSV(FilePath);
            var forum = _forums.FirstOrDefault(f => f.Id == id);
            if (forum != null)
            {
                forum.Location = _locationRepository.GetById(forum.Location.Id);
                forum.Creator = _userRepository.GetById(forum.Creator.Id);
            }
            return forum;
        }
    }
}