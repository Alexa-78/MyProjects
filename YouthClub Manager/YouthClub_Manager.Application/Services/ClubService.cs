using YouthClub_Manager.Application.DTOs;
using YouthClub_Manager.Application.Interfaces;
using YouthClub_Manager.Core.Entities;

namespace YouthClub_Manager.Application.Services
{
    public class ClubService
    {
        private readonly IClubRepository _clubRepository;

        public ClubService(IClubRepository clubRepository)
        {
            _clubRepository = clubRepository;
        }

        public async Task<List<ClubDto>> GetAllClubsAsync()
        {
            var clubs = await _clubRepository.GetAllClubsAsync();

            return clubs.Select(v => new ClubDto
            {
                Id = v.Id,
                Name = v.Name,
                ShortName = v.ShortName,
                City = v.City,
                Email = v.Email,
                IsActive = v.IsActive
            }).ToList();
        }

        public async Task<ClubDto?> GetClubByIdAsync(Guid id)
        {
            var club = await _clubRepository.GetClubByIdAsync(id);

            if (club == null)
                return null;

            return new ClubDto
            {
                Id = club.Id,
                Name = club.Name,
                ShortName = club.ShortName,
                City = club.City,
                Email = club.Email,
                IsActive = club.IsActive
            };
        }

        public async Task<ClubDto> CreateClubAsync(ClubDto club)
        {
            if (string.IsNullOrWhiteSpace(club.Name))
            {
                throw new ArgumentException("The club name must not be empty");
            }

            var newClub = new Club
            {
                Name = club.Name.Trim(),
                ShortName = club.ShortName,
                City = club.City,
                Email = club.Email,
                IsActive = true
            };

            var createdClub = await _clubRepository.CreateClubAsync(newClub);

            return new ClubDto
            {
                Id = createdClub.Id,
                Name = createdClub.Name,
                ShortName = createdClub.ShortName,
                City = createdClub.City,
                Email = createdClub.Email,
                IsActive = createdClub.IsActive
            };
        }
    }
}
