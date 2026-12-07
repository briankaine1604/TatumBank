using System;
using Dapper;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace TatumBank.Infrastructure.Database
{
    public class UtcDateTimeHandler : SqlMapper.TypeHandler<DateTime>
    {
        public override void SetValue(IDbDataParameter parameter, DateTime value)
        {
            parameter.Value = value.Kind == DateTimeKind.Local
                ? value.ToUniversalTime()
                : value;
        }

        public override DateTime Parse(object value) =>
            DateTime.SpecifyKind((DateTime)value, DateTimeKind.Utc);
    }
}
