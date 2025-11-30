using PowerArgs;

namespace ResXManager
{
    /// <summary>
    /// Input parameters defining the fill action.
    /// </summary>
    public class FillActionArguments
    {
        /// <summary>
        /// The name of the source .resx file.
        /// </summary>
        [ArgRequired, ArgDescription("The name of the source .resx file."), ArgPosition(1)]
        public string Source { get; set; } = string.Empty;

        /// <summary>
        /// The name of the target .resx file.
        /// </summary>
        [ArgRequired, ArgDescription("The name of the target .resx file."), ArgPosition(2)]
        public string Target { get; set; } = string.Empty;

        /// <summary>
        /// Flag to determine whether to sort the target .resx file.
        /// </summary>
        [ArgDefaultValue(true), ArgDescription("Flag to determine whether to sort the target .resx file."),
         ArgPosition(3)]
        public bool Sort { get; set; } = true;

        /// <summary>
        /// Flag to determine whether to copy comments from the source to the target .resx file.
        /// </summary>
        [ArgDefaultValue(false), ArgDescription("Flag to determine whether to copy comments from the source to the target .resx file."), ArgPosition(4)]
        public bool CopyComments { get; set; }
    }
}