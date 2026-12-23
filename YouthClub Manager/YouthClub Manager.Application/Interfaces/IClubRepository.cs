using System;
using System.Collections.Generic;
using System.Text;
using YouthClub_Manager.Application.DTOs;
using YouthClub_Manager.Core.Entities;

namespace YouthClub_Manager.Application.Interfaces
{
    public interface IClubRepository
    {
        Task<List<Club>> GetAllClubsAsync();

        Task<Club?> GetClubByIdAsync(Guid id);

        Task<Club> CreateClubAsync(Club club);

        //Task<List<ClubDto>> GetAllClubsAsync();

        //Task<ClubDto?> GetClubByIdAsync(Guid id);

        //Task<ClubDto> CreateClubAsync(Club club);


    }
}
