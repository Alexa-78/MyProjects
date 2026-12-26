using YouthClub_Manager.Application.DTOs;
using YouthClub_Manager.Application.Interfaces;
using YouthClub_Manager.Infrastructure.Data;
using YouthClub_Manager.Core.Entities;
using Microsoft.EntityFrameworkCore;


namespace YouthClub_Manager.Infrastructure.Repositories
{
    public class ClubRepository : IClubRepository
    {
        private readonly ApplicationDbContext _context;

        public ClubRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Club>> GetAllClubsAsync()
        {
            return await _context.Clubs
        .AsNoTracking()
        .ToListAsync();
        }

        public async Task<Club?> GetClubByIdAsync(Guid id)
        {
            return await _context.Clubs
        .AsNoTracking()
        .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<Club> CreateClubAsync(Club club)
        {
            _context.Clubs.Add(club);

            await _context.SaveChangesAsync();

            return club;
        }
    }
}
