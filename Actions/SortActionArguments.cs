using PowerArgs;

namespace ResXManager
{
    /// <summary>
    /// Input parameters defining the sort action.
    /// </summary>
    public class SortActionArguments
    {
        /// <summary>
        /// The filename of .resx file to sort.
        /// </summary>
        [ArgRequired, ArgDescription("The filename of .resx file to sort."), ArgPosition(1)]
        public string FileName { get; set; } = string.Empty;
    }
}
