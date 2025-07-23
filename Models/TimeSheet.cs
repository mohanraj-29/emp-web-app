namespace Emp_Web_App.Models
{
    public class TimeSheet
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Project { get; set; }
        public double Hours { get; set; }
        public string Remarks { get; set; }
        public string Task { get; set; }
    }
}
