using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PillSync.Client.Models
{
    // Модель для экранов Home, Medications и AiCheck
    public class MedicationDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("activeIngredient")]
        public string? ActiveIngredient { get; set; }

        [JsonPropertyName("dose")]
        public string Dose { get; set; } = string.Empty;

        [JsonPropertyName("doseUnit")]
        public string DoseUnit { get; set; } = string.Empty;

        [JsonPropertyName("form")]
        public string? Form { get; set; }

        [JsonPropertyName("releaseForm")]
        public string? ReleaseForm { get; set; }

        [JsonPropertyName("frequency")]
        public string Frequency { get; set; } = "Daily";

        [JsonPropertyName("interval")]
        public int Interval { get; set; } = 1;

        [JsonPropertyName("dosesPerDay")]
        public int DosesPerDay { get; set; } = 1;

        [JsonPropertyName("intakeTimes")]
        public List<string> IntakeTimes { get; set; } = new();

        [JsonPropertyName("startDate")]
        public DateTime StartDate { get; set; }

        [JsonPropertyName("endDate")]
        public DateTime? EndDate { get; set; }

        [JsonPropertyName("instructions")]
        public string? Instructions { get; set; }
    }
}