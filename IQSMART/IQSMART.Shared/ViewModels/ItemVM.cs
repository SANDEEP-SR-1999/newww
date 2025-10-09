using IQSMART.Shared.Data.Master.Inventory;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IQSMART.Shared.ViewModels
{
    public class ItemVM
    {
        public int ItemId { get; set; }
        [Required(ErrorMessage = "Please select the ItemCode")]
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public decimal Rate { get; set; }
        [Required(ErrorMessage ="Please Select The UOM")]
        public string?  measureUnit { get; set; }
        public string HsnCode { get; set; }
        public string SacCode { get; set; }
        public decimal CGstRate { get; set; }
        public decimal SGstRate { get; set; }
        public decimal IGstRate { get; set; }
    }
}
