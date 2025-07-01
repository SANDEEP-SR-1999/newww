using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.General
{
    public class ContactPerson
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Customer")]
        public int CustId { get; set; }

        public Customer Customer { get; set; }

        [StringLength(50)]
        public string? ContactPersonName { get; set; }

        [StringLength(33)]
        public string? PhoneNo { get; set; }

        [StringLength(50)]

        public string? Email { get; set; }

        [StringLength(50)]
        public string? Designation { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }
    }
}
