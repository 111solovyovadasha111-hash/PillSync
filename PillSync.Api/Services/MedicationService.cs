using Microsoft.EntityFrameworkCore;
using PillSync.Data.Data;
using PillSync.DTO.DTOs;
using PillSync.Models;
using PillSync.Models.Dtos;

namespace PillSync.Api.Services;

public class MedicationService : IMedicationService
{
    private readonly AppDbContext _context;
    private readonly IScheduleService _scheduleService;

    public MedicationService(AppDbContext context, IScheduleService scheduleService)
    {
        _context = context;
        _scheduleService = scheduleService;
    }

    public async Task<List<Medication>> GetAllForUserAsync(string userId)
    {
        return await _context.Medications
            .Where(m => m.UserId == userId)
            .ToListAsync();
    }

    public async Task<Medication> CreateAsync(string userId, MedicationCreateDto dto)
    {
        // Валидация периода приёма
        if (dto.EndDate.HasValue && dto.EndDate.Value < dto.StartDate)
            throw new ArgumentException("Дата окончания не может быть раньше даты начала.");

        var medication = new Medication
        {
            Name = dto.Name,
            ActiveIngredient = dto.ActiveIngredient,
            Dose = dto.Dose,
            DoseUnit = dto.DoseUnit,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            UserId = userId,
            ReleaseForm = dto.ReleaseForm,
            Frequency = dto.Frequency,
            Interval = dto.Interval,
            DosesPerDay = dto.DosesPerDay,
            IntakeTimes = dto.IntakeTimes
        };

        _context.Medications.Add(medication);
        await _context.SaveChangesAsync();

        // Генерируем события приёма для нового препарата
        await _scheduleService.GenerateEventsForMedicationAsync(medication);

        return medication;
    }

    public async Task<bool> UpdateAsync(string userId, int id, MedicationUpdateDto dto)
    {
        var medication = await _context.Medications
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

        if (medication == null) return false;

        // Валидация периода приёма
        if (dto.EndDate.HasValue && dto.EndDate.Value < dto.StartDate)
            throw new ArgumentException("Дата окончания не может быть раньше даты начала.");

        // Обновляем поля
        medication.Name = dto.Name;
        medication.ActiveIngredient = dto.ActiveIngredient;
        medication.Dose = dto.Dose;
        medication.DoseUnit = dto.DoseUnit;
        medication.StartDate = dto.StartDate;
        medication.EndDate = dto.EndDate;
        medication.ReleaseForm = dto.ReleaseForm;
        medication.Frequency = dto.Frequency;
        medication.Interval = dto.Interval;
        medication.DosesPerDay = dto.DosesPerDay;
        medication.IntakeTimes = dto.IntakeTimes;

        await _context.SaveChangesAsync();

        // Удаляем старые события на будущее и генерируем новые
        await _scheduleService.ClearFutureEventsForMedicationAsync(medication.Id);
        await _scheduleService.GenerateEventsForMedicationAsync(medication);

        return true;
    }

    public async Task<bool> DeleteAsync(string userId, int id)
    {
        var medication = await _context.Medications
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

        if (medication == null) return false;

        _context.Medications.Remove(medication);
        await _context.SaveChangesAsync();
        return true;
    }
}