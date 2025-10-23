namespace Kernel.State
{
    public class ProcessCancelManager
    {
        public Guid ProcessId { get; set; }
        public CancellationTokenSource CancellationTokenSource { get; set; } = new CancellationTokenSource();

        public ProcessCancelManager(Guid guid) 
        {
            ProcessId = guid;
        }
    }
}
