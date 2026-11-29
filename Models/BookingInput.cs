using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace RoomBooking.Models;

public class BookingInput : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите аудиторию.")]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Укажите ФИО преподавателя.")]
    [StringLength(100, ErrorMessage = "ФИО должно быть не длиннее 100 символов.")]
    public string TeacherName { get; set; } = "";

    [Required(ErrorMessage = "Выберите дату.")]
    public string Date { get; set; } = "";

    [Required(ErrorMessage = "Укажите время начала.")]
    public string StartTime { get; set; } = "";

    [Required(ErrorMessage = "Укажите время окончания.")]
    public string EndTime { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!DateOnly.TryParseExact(Date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _))
            yield return new ValidationResult("Укажите существующую дату в формате ГГГГ-ММ-ДД.", new[] { nameof(Date) });

        var validStart = TimeOnly.TryParseExact(StartTime, "HH:mm", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var start);
        var validEnd = TimeOnly.TryParseExact(EndTime, "HH:mm", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var end);

        if (!validStart)
            yield return new ValidationResult("Время начала должно быть в формате ЧЧ:ММ.", new[] { nameof(StartTime) });
        if (!validEnd)
            yield return new ValidationResult("Время окончания должно быть в формате ЧЧ:ММ.", new[] { nameof(EndTime) });
        if (validStart && validEnd && start >= end)
            yield return new ValidationResult("Начало должно быть раньше окончания.", new[] { nameof(EndTime) });
    }
}
