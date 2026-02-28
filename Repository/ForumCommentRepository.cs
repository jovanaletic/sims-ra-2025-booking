using BookingApp.Domain.Model;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class ForumCommentRepository
    {
        private const string FilePath = "../../../Resources/Data/forumComments.csv";
        private readonly Serializer<ForumComment> _serializer;
        private List<ForumComment> _comments;
        private readonly UserRepository _userRepository;

        public ForumCommentRepository()
        {
            _serializer = new Serializer<ForumComment>();
            _userRepository = new UserRepository();
            _comments = _serializer.FromCSV(FilePath);
        }

        public List<ForumComment> GetAll()
        {
            _comments = _serializer.FromCSV(FilePath);
            foreach (var comment in _comments)
            {
                comment.User = _userRepository.GetById(comment.User.Id);
            }
            return _comments;
        }

        public ForumComment Save(ForumComment comment)
        {
            comment.Id = NextId();
            _comments = _serializer.FromCSV(FilePath);
            _comments.Add(comment);
            _serializer.ToCSV(FilePath, _comments);
            return comment;
        }

        public int NextId()
        {
            _comments = _serializer.FromCSV(FilePath);
            if (_comments.Count < 1)
            {
                return 1;
            }
            return _comments.Max(c => c.Id) + 1;
        }

        public List<ForumComment> GetByForum(int forumId)
        {
            _comments = _serializer.FromCSV(FilePath);
            var forumComments = _comments.FindAll(c => c.ForumId == forumId);
            foreach (var comment in forumComments)
            {
                comment.User = _userRepository.GetById(comment.User.Id);
            }
            return forumComments;
        }

        // NOVO - Metoda za povećanje broja prijava
        public void IncrementReportCount(int commentId)
        {
            _comments = _serializer.FromCSV(FilePath);
            var comment = _comments.FirstOrDefault(c => c.Id == commentId);
            if (comment != null)
            {
                comment.ReportCount++;
                _serializer.ToCSV(FilePath, _comments);
            }
        }
    }
}