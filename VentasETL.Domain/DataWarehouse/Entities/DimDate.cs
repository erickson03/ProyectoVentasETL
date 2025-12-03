namespace VentasETL.Domain.DataWarehouse.Entities
{
    /// <summary>
    /// Dimensión de tiempo (calendarizada).
    /// </summary>
    public class DimDate
    {
        public int DateKey { get; set; }           // PK (YYYYMMDD)

        public DateTime Date { get; set; }
        public int Year { get; set; }
        public byte Quarter { get; set; }
        public byte Month { get; set; }
        public string MonthName { get; set; } = null!;
        public byte Day { get; set; }
        public byte DayOfWeek { get; set; }
        public byte WeekOfYear { get; set; }
        public bool IsWeekend { get; set; }
    }
}
