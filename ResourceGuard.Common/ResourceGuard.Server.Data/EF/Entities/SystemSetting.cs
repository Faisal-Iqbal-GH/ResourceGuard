using ResourceGuard.Server.Data.EF.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResourceGuard.Server.Data.EF.Entities
{
    public class SystemSetting
    {
        public int Id { get; set; }
        public string? BusinessName { get; set; }
        // This single setting determines if the UI shows "Meters" or "Kgs"
        public IndustryType ActiveIndustry { get; set; }
    }
}
