using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Contracts.MessageContracts.CommonContracts
{
    public class ResponseStatus
    {
        [Column("ID")]
        public int Id { get; set; }
        public bool IsSuccess { get; set; }

        [Column("IsError")]
        public bool IsError { get; set; }

        [Column("IsValidation")]
        public bool IsValidation { get; set; }

        [Column("Comment")]
        public string Comment { get; set; }
        public List<ErrorOrValidationMessage> lstErrorsOrValidations { get; set; }
        public string AuthToken { get; set; }
        public string SessionID { get; set; }
        public ResponseStatus()
        {
            IsSuccess = true;
            IsError = false;
            IsValidation = false;
            AuthToken = String.Empty;
            SessionID = String.Empty;
            lstErrorsOrValidations = new List<ErrorOrValidationMessage>();
            Comment = String.Empty;
        }
    }
}
