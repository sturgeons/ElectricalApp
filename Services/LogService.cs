using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricalApp
{
    internal static class LogService
    {

        public static readonly BaseRepository<BusinessLogModel> BusinessLog = new BaseRepository<BusinessLogModel>();

    }
}
