using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Contracts.MessageContracts.CommonContracts
{
    public class Paging
    {
        public int Skip { get; set; }

        public int Take { get; set; }

        public int RecordCount { get; set; }

        public string? SortByText { get; set; }

        public int SortOrder { get; set; }
    }
}
