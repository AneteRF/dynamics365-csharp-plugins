
using System;
using Microsoft.Xrm.Sdk;
using Dynamics365.Plugins.Core;

namespace Dynamics365.Plugins.Cases
{
    /// <summary>
    /// Automatically creates a follow-up task
    /// for high-priority customer service cases.
    /// </summary>
    public sealed class CaseTaskCreationPlugin : BasePlugin
    {
        private const int HighPriority = 1;
        private const int FollowUpHours = 24;
        private const int TaskDurationMinutes = 30;

        protected override void ExecutePlugin(
            IPluginExecutionContext context,
            IOrganizationService service,
            ITracingService tracingService)
        {
            var pluginContext = new PluginContext(context);

            if (!pluginContext.IsCreate ||
                !pluginContext.IsPostOperation ||
                pluginContext.EntityName != "incident")
            {
                return;
            }

            var caseId = pluginContext.EntityId;

            if (caseId == Guid.Empty)
            {
                throw new InvalidPluginExecutionException(
                    "Unable to identify the created case.");
            }

            var postImage = pluginContext.GetPostImage();

            if (postImage == null)
            {
                throw new InvalidPluginExecutionException(
                    "The required PostImage is not configured.");
            }

            var priority = postImage
                .GetAttributeValue<OptionSetValue>("prioritycode");

            // Only high-priority cases require follow-up.
            if (priority?.Value != HighPriority)
            {
                tracingService.Trace(
                    "Task creation skipped: case is not high priority.");

                return;
            }

            CreateFollowUpTask(
                service,
                tracingService,
                caseId,
                postImage);
        }

        private static void CreateFollowUpTask(
            IOrganizationService service,
            ITracingService tracingService,
            Guid caseId,
            Entity postImage)
        {
            var ticketNumber = postImage
                .GetAttributeValue<string>("ticketnumber");

            var owner = postImage
                .GetAttributeValue<EntityReference>("ownerid");

            if (owner == null)
            {
                throw new InvalidPluginExecutionException(
                    "Unable to identify the case owner.");
            }

            var createdOn = postImage
                .GetAttributeValue<DateTime?>("createdon")
                ?? DateTime.UtcNow;

            var task = new Entity("task");

            task["subject"] =
                $"Follow-up required - {ticketNumber}";

            task["description"] =
                "Review the high-priority case, contact the " +
                "customer and document the next steps.";

            task["regardingobjectid"] =
                new EntityReference("incident", caseId);

            task["ownerid"] = owner;

            task["prioritycode"] =
                new OptionSetValue(HighPriority);

            task["scheduledstart"] = createdOn;

            task["scheduledend"] =
                createdOn.AddHours(FollowUpHours);

            task["scheduleddurationminutes"] =
                TaskDurationMinutes;

            var taskId = service.Create(task);

            tracingService.Trace(
                "Follow-up task created successfully. " +
                "Case ID: {0} | Task ID: {1}",
                caseId,
                taskId);
        }
    }
}
