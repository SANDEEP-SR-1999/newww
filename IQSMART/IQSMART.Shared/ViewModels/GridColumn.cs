namespace IQSMART.Shared.ViewModels
{
    public class GridColumn
    {
        public string Title { get; set; }
        public string Field { get; set; }
        public bool IsVisible { get; set; } = false;
        public bool IsDate { get; set; } = false;
    }
}
