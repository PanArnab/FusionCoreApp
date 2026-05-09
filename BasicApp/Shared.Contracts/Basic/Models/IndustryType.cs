using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Contracts.Basic.Models
{
    public class IndustryType
    {
        [Column("IT_Id")]
        public int IndustryTypeId { get; set; }

        [Column("IT_Company_Id")]
        public int CompanyId { get; set; }

        [Column("IT_Name")]
        public string IndustryTypeName { get; set; }

        [Column("IT_Code")]
        public string IndustryTypeCode { get; set; }

        [Column("IT_IS_Id")]
        public int IndustrySectorId { get; set; }

        [Column("IS_Name")] // Added to hold the name of the Industry Sector
        public string IndustrySectorName { get; set; }

        [Column("IT_IsActive")]
        public bool IsActive { get; set; }

        [Column("IT_CreatedBy_Emp_Id")]
        public int CreatedByEmployeeId { get; set; }

        [Column("IT_IsDeleted")]            // Added 
        public bool IsDeleted { get; set; }
    }
}
