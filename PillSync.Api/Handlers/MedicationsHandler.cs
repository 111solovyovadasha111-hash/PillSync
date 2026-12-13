using FluentValidation;
using PillSync.Api.Services;
using PillSync.DTO;
using PillSync.Models;

namespace PillSync.Api.Handlers;

/// <summary>
/// Обработчик всех операций с препаратами (CRUD).
/// </summary>
public class MedicationsHandler
{
    private readonly IMedicationService _medicationService;
    private readonly IValidator<MedicationCreateDto> _createValidator;
    private readonly IValidator<MedicationUpdateDto> _updateValidator;

    public MedicationsHandler(
        IMedicationService medicationService,
        IValidator<MedicationCreateDto> createValidator,
        IValidator<MedicationUpdateDto> updateValidator)
    {
        _medicationService = medicationService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Получить все препараты пользователя.
    /// </summary>
    public async Task<List<Medication>> GetAllAsync(string userId)
    {
        return await _medicationService.GetAllForUserAsync(userId);
    }

    /// <summary>
    /// Создать новый препарат.
    /// </summary>
    public async Task<(Medication? Result, List<string>? Errors)> CreateAsync(string userId, MedicationCreateDto dto)
    {
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return (null, validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var medication = await _medicationService.CreateAsync(userId, dto);
        return (medication, null);
    }

    /// <summary>
    /// Обновить существующий препарат.
    /// </summary>
    public async Task<(bool Success, List<string>? Errors)> UpdateAsync(string userId, int id, MedicationUpdateDto dto)
    {
        var validationResult = await _updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return (false, validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var success = await _medicationService.UpdateAsync(userId, id, dto);
        return (success, null);
    }

    /// <summary>
    /// Удалить препарат.
    /// </summary>
    public async Task<bool> DeleteAsync(string userId, int id)
    {
        return await _medicationService.DeleteAsync(userId, id);
    }
}