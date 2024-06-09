using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Application.UseCases
{
    public class ForumCommentService
    {
        private readonly IForumCommentRepository _commentRepository;
        private AccommodationService _accommodationService;
        private AccommodationReservationService _accommodationReservationService;
        private UserService _userService;
        private ForumService _forumService;

        public ForumCommentService(IForumCommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }
        public ForumCommentService(IForumCommentRepository commentRepository, ForumService forumService,AccommodationReservationService accommodationReservationService, UserService userService, AccommodationService accommodationService)
        {
            _commentRepository = commentRepository;
            _accommodationReservationService = accommodationReservationService;
            _accommodationService = accommodationService;
            _forumService = forumService;
            _userService = userService;
        }


        public List<ForumComment> GetAll()
        {
            return _commentRepository.GetAll();
        }
        public ForumComment Save(ForumComment comment)
        {
            return _commentRepository.Save(comment);
        }
        public void Delete(ForumComment comment)
        {
            _commentRepository.Delete(comment);
        }
        public ForumComment Update(ForumComment comment)
        {
            return _commentRepository.Update(comment);
        }
        public ForumComment GetById(int id)
        {
            return _commentRepository.GetById(id);
        }
        public List<ForumComment> GetByForumId(int forumId)
        {
            return _commentRepository.GetByForumId(forumId);
        }
        public List<ForumComment> GetByUserId(int userId)
        {
            return _commentRepository.GetByUserId(userId);
        }
        public ForumComment SaveComment(Forum forum, string comment, AccommodationService AccommodationService, AccommodationReservationService ReservationService)
        {
            bool wasPresent = WasGuestPresent(forum, AccommodationService, ReservationService);
            return Save(new ForumComment(forum.UserId, forum.Id, comment, wasPresent, 0));

        }

        public bool WasGuestPresent(Forum forum, AccommodationService AccommodationService, AccommodationReservationService ReservationService)
        {
            bool wasPresent = false;
            AccommodationReservationService accommodationReservationService = ReservationService;
            AccommodationService accommodationService = AccommodationService;
            List<AccommodationReservation> accommodationReservations = accommodationReservationService.GetAll().Where(a => a.GuestId == forum.UserId).ToList();
            List<int> reservationAccommodationIds = accommodationReservations.Select(r => r.AccommodationId).ToList();
            List<Accommodation> accommodations = accommodationService.GetAll().Where(a => reservationAccommodationIds.Contains(a.AccommodationId)).ToList();
            foreach (var accommodation in accommodations)
            {
                if (accommodation.LocationId == forum.LocationId)
                {
                    wasPresent = true;
                    break;
                }
            }
            return wasPresent;
        }

        public void IsForumUseful(int id)
        {
            var forum = _forumService.GetById(id);
            var comments = GetByForumId(forum.Id);
            int usefulOwner = 0;
            int usefulGuest = 0;
            foreach (var comment in comments)
            {
                var user = _userService.GetById(comment.UserId);
                if (user.Role == Role.OWNER)
                {
                    usefulOwner++;
                }
                else
                {
                    if (comment.WasPresent == true)
                    {
                        usefulGuest++;
                    }
                }
            }

            if (usefulOwner >= 10 && usefulGuest >= 20)
            {
                forum.IsUsefull = true;
                _forumService.Update(forum);
            }
        }

    }
}
