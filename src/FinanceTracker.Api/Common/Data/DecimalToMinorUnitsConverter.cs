using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FinanceTracker.Api.Common.Data;

/// <summary>
/// Stores <see cref="decimal"/> amounts in SQLite as a <see cref="long"/> count of minor units
/// (cents, i.e. amount x 100). SQLite has no native decimal type, and integers keep
/// SUM, comparison and ordering exact in SQL.
/// </summary>
public class DecimalToMinorUnitsConverter : ValueConverter<decimal, long>
{
    private const decimal MinorUnitsPerUnit = 100m;

    /// <summary>Creates the converter.</summary>
    public DecimalToMinorUnitsConverter()
        : base(
            amount => (long)Math.Round(amount * MinorUnitsPerUnit, 0, MidpointRounding.AwayFromZero),
            minorUnits => minorUnits / MinorUnitsPerUnit)
    {
    }
}
