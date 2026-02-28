using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class ForumService
    {
        private readonly ForumRepository _forumRepository;
        private readonly ForumCommentRepository _commentRepository;
        private readonly LocationRepository _locationRepository;
        private readonly UserRepository _userRepository;

        public ForumService()
        {
            _forumRepository = new ForumRepository();
            _commentRepository = new ForumCommentRepository();
            _locationRepository = new LocationRepository();
            _userRepository = new UserRepository();
        }

        public List<ForumDTO> GetAllForums()
        {
            var forums = _forumRepository.GetAll();
            var forumDtos = new List<ForumDTO>();
            foreach (var forum in forums)
            {
                var forumDto = new ForumDTO(forum);
                var comments = _commentRepository.GetByForum(forum.Id);
                forumDto.Comments = comments.Select(c => new ForumCommentDTO(c)).ToList();
                forumDtos.Add(forumDto);
            }
            return forumDtos;
        }

        public ForumDTO CreateForum(string title, LocationDTO locationDto, UserDTO userDto, string firstComment)
        {
            var location = locationDto.ToLocation();
            var user = userDto.ToUser();
            var forum = new Forum(title, location, user);
            var savedForum = _forumRepository.Save(forum);

            var comment = new ForumComment(savedForum.Id, DateTime.Now, firstComment, user);
            _commentRepository.Save(comment);

            var forumDto = new ForumDTO(savedForum);
            var comments = _commentRepository.GetByForum(savedForum.Id);
            forumDto.Comments = comments.Select(c => new ForumCommentDTO(c)).ToList();
            return forumDto;
        }

        public void AddComment(int forumId, string text, UserDTO userDto)
        {
            var user = userDto.ToUser();
            var comment = new ForumComment(forumId, DateTime.Now, text, user);
            _commentRepository.Save(comment);
        }

        public void CloseForum(int forumId)
        {
            var forum = _forumRepository.GetById(forumId);
            if (forum != null)
            {
                forum.IsOpen = false;
                _forumRepository.Update(forum);
            }
        }

        public List<LocationDTO> GetAllLocations()
        {
            return _locationRepository.GetAll().Select(l => new LocationDTO(l)).ToList();
        }

        public ForumDTO GetForumWithComments(int forumId)
        {
            var forum = _forumRepository.GetById(forumId);
            if (forum == null) return null;

            var forumDto = new ForumDTO(forum);
            var comments = _commentRepository.GetByForum(forumId);
            forumDto.Comments = comments.Select(c => new ForumCommentDTO(c)).ToList();
            return forumDto;
        }

        public bool CanCloseForum(int forumId, UserDTO userDto)
        {
            var forum = _forumRepository.GetById(forumId);
            return forum != null && forum.Creator.Id == userDto.Id && forum.IsOpen;
        }

        // NOVO - Metoda za prijavljivanje komentara
        public void ReportComment(int commentId)
        {
            _commentRepository.IncrementReportCount(commentId);
        }
    }
}