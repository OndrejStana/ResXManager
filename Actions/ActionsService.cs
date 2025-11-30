using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Resources.NetStandard;
using Microsoft.Extensions.Logging;
using PowerArgs;

namespace ResXManager
{
    /// <summary>
    /// Represents a service responsible for running actions specified via command-line arguments.
    /// </summary>
    [ArgExceptionBehavior(ArgExceptionPolicy.StandardExceptionHandling)]
    public class ActionsService
    {
        private readonly ILogger<ActionsService> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionsService"/> class.
        /// </summary>
        public ActionsService()
        {
            using var loggerFactory = LoggerFactory
                .Create(loggingBuilder => loggingBuilder
                    .SetMinimumLevel(LogLevel.Trace)
                    .AddConsole());

            _logger = loggerFactory.CreateLogger<ActionsService>();
        }

        /// <summary>
        /// Action that shows Help.
        /// </summary>
        [HelpHook, ArgShortcut("-?"), ArgDescription("Shows this help.")]
        public bool Help { get; set; }

        /// <summary>
        /// Action that populates missing resources from the source resource file into the target resource file.
        /// <param name="args">Input parameters defining the action</param>
        /// </summary>
        [ArgActionMethod, ArgDescription("Populates missing resources from the source resource file into the target resource file.")]
        public void Fill(FillActionArguments args)
        {
            try
            {
                _logger.LogInformation("The Fill action has initialized. Arguments: Source: '{0}', Target: '{1}', Sort: '{2}', CopyComments: '{3}'.",
                    args.Source, args.Target, args.Sort, args.CopyComments);

                var sourceResources = LoadResources(args.Source);
                var targetResources = LoadResources(args.Target);
                var missingResources = GetMissingResources(sourceResources, targetResources, args.CopyComments);
                var populatedTargetResources = targetResources.Concat(missingResources).ToList();
                if (args.Sort)
                {
                    SortResources(populatedTargetResources);
                }
                WriteResources(args.Target, populatedTargetResources);
            
                _logger.LogInformation("The Fill action finished successfully. Populated resources: '{0}'.",
                    string.Join(",", missingResources.Select(x=> x.Name)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "The Fill action failed.");
            }
        }

        /// <summary>
        /// Action that sorts the contents of the .resx file.
        /// <param name="args">Input parameters defining the action</param>
        /// </summary>
        [ArgActionMethod, ArgDescription("Sorts the contents of the .resx file.")]
        public void Sort(SortActionArguments args)
        {
            try
            {
                _logger.LogInformation("The Sort action has initialized. Arguments: FileName: '{0}'.", args.FileName);

                var resources = LoadResources(args.FileName);
                SortResources(resources);
                WriteResources(args.FileName, resources);

                _logger.LogInformation("The Sort action finished successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "The Sort action failed.");
            }
        }

        private static List<Resource> LoadResources(string fileName)
        {
            using var resxSet = new ResXResourceReader(fileName);
            resxSet.UseResXDataNodes = true;

            return (resxSet.Cast<DictionaryEntry>()
                .Select(res => new Resource
                {
                    Name = res.Key.ToString()!,
                    Value = (((ResXDataNode)res.Value!)).GetValue((System.ComponentModel.Design.ITypeResolutionService)null!).ToString()!,
                    Comment = ((ResXDataNode)res.Value).Comment
                })).ToList();
        }

        private static List<Resource> GetMissingResources(List<Resource> source, List<Resource> target, bool includeComments)
        {
            var sourceList = includeComments
                ? source
                : source.Select(resource => new Resource
                {
                    Name = resource.Name,
                    Value = resource.Value,
                    Comment = null
                });
            return sourceList.ExceptBy(target.Select(x => x.Name), t => t.Name).ToList();
        }

        private static void SortResources(List<Resource> list)
        {
            list.Sort((pair1, pair2) => string.Compare(pair1.Name, pair2.Name, StringComparison.OrdinalIgnoreCase));
        }

        private static void WriteResources(string filename, List<Resource> resources)
        {
            using var resxSet = new ResXResourceWriter(filename);
            foreach (var entry in resources)
            {
                resxSet.AddResource(new ResXDataNode(entry.Name, entry.Value)
                {
                    Comment = entry.Comment
                });
            }
        }
    }
}
