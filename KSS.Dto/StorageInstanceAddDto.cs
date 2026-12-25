namespace KSS.Dto
{
    public class StorageInstanceAddDto
    {
        public string InstanceCode { get; set; }
        public string BaseUrl { get; set; }
        public int MaxPersonCount { get; set; } = 5000;
        public string Category { get; set; }
    }
}
