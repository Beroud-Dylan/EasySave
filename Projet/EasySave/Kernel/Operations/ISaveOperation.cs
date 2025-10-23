using Kernel.Data;
using Services;

namespace Kernel.Operations
{
    /// <summary>
    /// Interface used to make any operations related to saving.
    /// </summary>
    public interface ISaveOperation
    {
        ResultWithStatus LaunchOperation(SaveWork work);
    }
}
