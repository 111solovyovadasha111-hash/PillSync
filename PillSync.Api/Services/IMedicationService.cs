using PillSync.DTO.DTOs;
using PillSync.Models;
using PillSync.Models.Dtos;

namespace PillSync.Api.Services;

public interface IMedicationService
{
    Task<List<Medication>> GetAllForUserAsync(string userId);
    Task<Medication> CreateAsync(string userId, MedicationCreateDto dto);
    Task<bool> UpdateAsync(string userId, int id, MedicationUpdateDto dto);
    Task<bool> DeleteAsync(string userId, int id);
}