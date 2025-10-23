namespace Services
{
    /// <summary>
    /// Class used to encapsulate a result from an operation (to make sure a function executed well for instance).
    /// </summary>
    public class ResultWithStatus
    {
        public bool Success
        {
            get => string.IsNullOrEmpty(Error);
        }
        public string Error { get; set; }

        public ResultWithStatus()
        {
            Error = "";
        }
        public ResultWithStatus(string error)
        {
            Error = error;
        }
    }

    /// <summary>
    /// Generic class derived from ResultWithStatus to be able to return any types of data.
    /// </summary>
    public class ResultWithStatus<T> : ResultWithStatus
    {
        public T Data { get; set; }

        public ResultWithStatus(T data) : base()
        { 
            Data = data;
        }
        public ResultWithStatus(string error) : base(error)
        {
            Data = default(T);
        }
    }
}
