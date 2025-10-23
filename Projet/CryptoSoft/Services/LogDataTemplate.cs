namespace Services
{
    public class LogDataTemplate
    {
        public string Date { get; set; }
        public string Level { get; set; }
        public string Message { get; set; }
        public object? Data { get; set; }
    }
}
