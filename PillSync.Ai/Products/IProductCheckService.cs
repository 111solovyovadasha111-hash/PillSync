using PillSync.DTO;

﻿namespace PillSync.Ai;
/// <summary>
/// извлекает информацию о взаимодействии препаратов и продукта. (кэш - SearchApi - парс черз ии - валидация - кэш)
/// </summary>
public interface IProductCheckService
{
    Task<ProductCheckResult> CheckAsync(string product, IReadOnlyList<MedicationInput> meds,
        CancellationToken ct = default);
}