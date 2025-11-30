namespace ResXManager
{
    /// <summary>
    /// Represents the resource properties from .resx file.
    /// </summary>
    public class Resource
    {
        /// <summary>
        /// Name of the resource.
        /// </summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// Value of the resource.
        /// </summary>
        public string Value { get; init; } = string.Empty;

        /// <summary>
        /// Comment of the resource.
        /// </summary>
        public string? Comment { get; init; }
    }
}
