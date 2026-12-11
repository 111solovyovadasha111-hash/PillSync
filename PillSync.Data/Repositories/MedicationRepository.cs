using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PillSync.Data;
using PillSync.Models;

namespace PillSync.Data.Repositories;

public sealed class MedicationRepository : IMedicationRepository
{
    private readonly AppDbContext _db;

    public MedicationRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Medication?> GetByIdAsync(
        string userId,
        int id,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);

        return _db.Medications
            .AsNoTracking()
            .FirstOrDefaultAsync(
                medication => medication.Id == id
                           && medication.UserId == userId,
                ct);
    }

    public async Task<IReadOnlyList<Medication>> GetAllAsync(
        string userId,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);

        return await _db.Medications
            .AsNoTracking()
            .Where(medication => medication.UserId == userId)
            .OrderBy(medication => medication.Id)
            .ToListAsync(ct);
    }

    public async Task<Medication> AddAsync(
        string userId,
        Medication medication,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);
        ArgumentNullException.ThrowIfNull(medication);
        medication.UserId = userId;

        _db.Medications.Add(medication);
        await _db.SaveChangesAsync(ct);

        return medication;
    }

    public async Task<bool> UpdateAsync(
        string userId,
        Medication medication,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);
        ArgumentNullException.ThrowIfNull(medication);

        var existing = await _db.Medications
            .FirstOrDefaultAsync(
                item => item.Id == medication.Id
                     && item.UserId == userId,
                ct);

        if (existing is null)
            return false;

        existing.Name = medication.Name;
        existing.ActiveIngredient = medication.ActiveIngredient;
        existing.Dose = medication.Dose;
        existing.DoseUnit = medication.DoseUnit;
        existing.StartDate = medication.StartDate;
        existing.EndDate = medication.EndDate;
        existing.Frequency = medication.Frequency;
        existing.Interval = medication.Interval;
        existing.DosesPerDay = medication.DosesPerDay;
        existing.MealRelation = medication.MealRelation;
        existing.MealOffsetMinutes = medication.MealOffsetMinutes;
        existing.IntakeTimes = medication.IntakeTimes.ToList();
        existing.ReleaseForm = medication.ReleaseForm;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(
        string userId,
        int id,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);

        var medication = await _db.Medications
            .FirstOrDefaultAsync(
                item => item.Id == id && item.UserId == userId,
                ct);

        if (medication is null)
            return false;

        _db.Medications.Remove(medication);
        await _db.SaveChangesAsync(ct);

        return true;
    }

    private static void EnsureUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException(
                "Не указан идентификатор текущего пользователя.",
                nameof(userId));
        }
    }
}