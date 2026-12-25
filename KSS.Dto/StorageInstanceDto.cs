namespace KSS.Dto
{
    public class StorageInstanceDto
    {
        public int Id { get; set; }
        public string InstanceCode { get; set; }
        public string BaseUrl { get; set; }
        public int CurrentPersonCount { get; set; }
        public int MaxPersonCount { get; set; }
        public bool IsActive { get; set; }
        public string Category { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
