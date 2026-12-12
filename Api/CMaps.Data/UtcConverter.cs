using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMaps.Data
{
    public class UtcConverter : ValueConverter<DateTime, DateTime>
    {
        public UtcConverter() : base( date => date.Kind == DateTimeKind.Utc ? date : date.ToUniversalTime(), date => DateTime.SpecifyKind(date, DateTimeKind.Utc))
        {}
    }
}
