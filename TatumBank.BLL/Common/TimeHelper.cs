using System;
using System.Collections.Generic;
using System.Text;

namespace TatumBank.BLL.Common
{
    public class TimeHelper
    {
        private static readonly TimeZoneInfo Lagos =
            TimeZoneInfo.FindSystemTimeZoneById("Africa/Lagos");
        

        public static DateTime ToLagos(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Lagos);
    }
}
