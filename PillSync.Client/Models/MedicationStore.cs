using System;
using System.Collections.Generic;

namespace PillSync.Client.Models
{
    // Упрощенная модель для отображения карточки на экране телефона
    public class ScheduledMedication
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "";
        public string Dose { get; set; } = "";
        public string Form { get; set; } = "";
        public string Frequency { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Today;
        public bool IsTaken { get; set; } = false;
    }

    // Хранилище в оперативной памяти браузера
    public static class MedicationStore
    {
        public static List<ScheduledMedication> Medications { get; set; } = new();
    }
}