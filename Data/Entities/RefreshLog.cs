namespace SalesAnalytics.Data.Entities
{
    public class RefreshLog
    {
        public int Id { get; set; }
        public DateTime RunAt { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
    }
}
