using AutoMapper;
using PhoneSysteam.Application.DTOs.PhoneDtos;
using PhoneSysteam.Application.Interfaces;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Application.Services;

public class PhoneService : IPhoneService
{
    private readonly IPhoneRepository _repo;
    private readonly IAppDbContext _context;

    public PhoneService(IPhoneRepository repo, IAppDbContext context)
    {
        _repo = repo;
        _context = context;
    }

    public async Task<PhoneCreateDto> CreateAsync(PhoneCreateDto dto)
    {
        var phone = new Phone
        {
            Name = dto.Name,
            Model = dto.Model,
            Color = dto.Color,
            CountryMadeIn = dto.CountryMadeIn,
            UserId = dto.UserId
        };

        var created = await _repo.AddAsync(phone);

        return new PhoneCreateDto
        {
            Name = created.Name,
            Model = created.Model,
            Color = created.Color,
            CountryMadeIn = created.CountryMadeIn,
            UserId = created.UserId
        };
    }

    public async Task<bool> DeleteAsync(long id)
    {
        return await _repo.DeleteAsync(id);
    }

    public async Task<List<PhoneResponseDto>> GetAllAsync()
    {
        var phones = await _repo.GetAllAsync();
        return phones.Select(p => new PhoneResponseDto
        {
            PhoneId = p.PhoneId,
            Name = p.Name,
            Model = p.Model,
            Color = p.Color,
            CountryMadeIn = p.CountryMadeIn,
            UserId = p.UserId
        }).ToList();
    }

    public async Task<PhoneResponseDto?> GetByIdAsync(long id)
    {
        var phone = await _repo.GetByIdAsync(id);
        if (phone == null) return null;

        return new PhoneResponseDto
        {
            PhoneId = phone.PhoneId,
            Name = phone.Name,
            Model = phone.Model,
            Color = phone.Color,
            CountryMadeIn = phone.CountryMadeIn,
            UserId = phone.UserId
        };
    }

    public async Task<List<PhoneResponseDto>> GetUserPhonesAsync(long userId)
    {
        var phones = await _repo.GetByUserIdAsync(userId);
        return phones.Select(p => new PhoneResponseDto
        {
            PhoneId = p.PhoneId,
            Name = p.Name,
            Model = p.Model,
            Color = p.Color,
            CountryMadeIn = p.CountryMadeIn,
            UserId = p.UserId
        }).ToList();
    }

    public async Task<PhoneResponseDto> UpdateAsync(long phoneId, PhoneUpdateDto dto)
    {
        var phone = await _repo.GetByIdAsync(phoneId);
        if (phone == null)
            throw new Exception("Phone not found");

        // Manual update
        phone.Name = dto.Name;
        phone.Model = dto.Model;
        phone.Color = dto.Color;
        phone.CountryMadeIn = dto.CountryMadeIn;

        var updated = await _repo.UpdateAsync(phone);

        return new PhoneResponseDto
        {
            PhoneId = updated.PhoneId,
            Name = updated.Name,
            Model = updated.Model,
            Color = updated.Color,
            CountryMadeIn = updated.CountryMadeIn,
            UserId = updated.UserId
        };
    }
}