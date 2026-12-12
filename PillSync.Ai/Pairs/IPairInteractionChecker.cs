using PillSync.DTO;

﻿namespace PillSync.Ai;
/// <summary>
/// проверка взаимодейсвия одной пары лекарств (кэш - SearchApi - парс - кэш)
/// </summary>

public interface IPairInteractionChecker
{
    Task<PairEvidence> CheckAsync(MedicationInput a, MedicationInput b, CancellationToken ct = default);
}