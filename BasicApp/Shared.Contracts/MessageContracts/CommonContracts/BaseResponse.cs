using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Contracts.MessageContracts.CommonContracts
{
    public class BaseResponse
    {
        public Paging? Paging { get; set; }
        public CallerInfo? CallerInfo { get; set; }
        public ResponseStatus? ResponseStatus { get; set; }
    }
}
