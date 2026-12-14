using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Domain.Enums
{
    /// <summary>
    /// The months of the year, numbered from zero so a value can be used directly as an index
    /// into <see cref="Entities.YearlyStatistics.PostsPerMonth"/>.
    /// </summary>
    /// <remarks>
    /// These values are zero-based, unlike <see cref="DateTime.Month"/>, which is one-based.
    /// </remarks>
    public enum Months
    {
        January,
        February,
        March,
        April,
        May,
        June,
        July,
        August,
        September,
        October,
        November,
        December
    }
}
