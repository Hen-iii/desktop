using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Shared.Dtos
{
    public sealed class MonthResponse
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }=string.Empty;
    }
}
