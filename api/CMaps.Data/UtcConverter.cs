using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CMaps.Data;

public class UtcConverter : ValueConverter<DateTime, DateTime>
{
    public UtcConverter() : base(
        // Al guardar: passa la data a UTC
        v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
        // Al llegir: marca-la com a UTC
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
    { }
}