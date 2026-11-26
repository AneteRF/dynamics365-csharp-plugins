
using Microsoft.Xrm.Sdk;
using Dynamics365.Plugins.Core;

namespace Dynamics365.Plugins.Cases
{
    /// <summary>
    /// Standardizes case information before creation
    /// using the Dataverse PreOperation stage.
    /// </summary>
    public sealed class CasePreOperationPlugin : BasePlugin
    {
        private const int HighPriority = 1;
        private const int NormalPriority = 2;

        private const int PhoneOrigin = 1;

        private const int ProblemCaseType = 2;

        protected override void ExecutePlugin(
            IPluginExecutionContext context,
            IOrganizationService service,
            ITracingService tracingService)
        {
            var pluginContext = new PluginContext(context);

            if (!pluginContext.IsCreate ||
                !pluginContext.IsPreOperation ||
                pluginContext.EntityName != "incident")
            {
                return;
            }

            var target = pluginContext.GetTarget();

            if (target == null)
            {
                return;
            }

            tracingService.Trace(
                "Starting case pre-operation processing.");

            NormalizeTitle(target);
            NormalizeDescription(target);
            SetDefaultOrigin(target);
            SetDefaultPriority(target);
            ApplyPriorityRules(target);

            tracingService.Trace(
                "Case pre-operation processing completed.");
        }

        private static void NormalizeTitle(Entity target)
        {
            var title = target
                .GetAttributeValue<string>("title");

            if (!string.IsNullOrWhiteSpace(title))
            {
                target["title"] = title.Trim();
            }
        }

        private static void NormalizeDescription(Entity target)
        {
            var description = target
                .GetAttributeValue<string>("description");

            if (!string.IsNullOrWhiteSpace(description))
            {
                target["description"] = description.Trim();
            }
        }

        private static void SetDefaultOrigin(Entity target)
        {
            var origin = target
                .GetAttributeValue<OptionSetValue>("caseorigincode");

            if (origin == null)
            {
                target["caseorigincode"] =
                    new OptionSetValue(PhoneOrigin);
            }
        }

        private static void SetDefaultPriority(Entity target)
        {
            var priority = target
                .GetAttributeValue<OptionSetValue>("prioritycode");

            if (priority == null)
            {
                target["prioritycode"] =
                    new OptionSetValue(NormalPriority);
            }
        }

        private static void ApplyPriorityRules(Entity target)
        {
            var caseType = target
                .GetAttributeValue<OptionSetValue>("casetypecode");

            // Business rule:
            // Problem cases must have high priority.
            if (caseType?.Value == ProblemCaseType)
            {
                target["prioritycode"] =
                    new OptionSetValue(HighPriority);
            }
        }
    }
}
