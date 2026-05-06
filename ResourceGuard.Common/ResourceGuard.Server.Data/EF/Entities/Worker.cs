using System;
using System.Collections.Generic;
using System.Text;

namespace ResourceGuard.Server.Data.EF.Entities
{
    public class Worker
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? ContactNumber { get; set; }
    }
}
