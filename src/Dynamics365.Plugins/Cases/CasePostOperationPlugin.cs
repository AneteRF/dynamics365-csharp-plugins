
using System;
using Microsoft.Xrm.Sdk;
using Dynamics365.Plugins.Core;

namespace Dynamics365.Plugins.Cases
{
    /// <summary>
    /// Creates an initial timeline note after
    /// a customer service case is created.
    /// </summary>
    public sealed class CasePostOperationPlugin : BasePlugin
    {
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

            tracingService.Trace(
                "Starting post-operation processing for case: {0}",
                caseId);

            CreateTimelineNote(
                service,
                tracingService,
                caseId,
                postImage,
                pluginContext.InitiatingUserId);

            tracingService.Trace(
                "Case post-operation processing completed.");
        }

        private static void CreateTimelineNote(
            IOrganizationService service,
            ITracingService tracingService,
            Guid caseId,
            Entity postImage,
            Guid initiatingUserId)
        {
            var ticketNumber = postImage
                .GetAttributeValue<string>("ticketnumber");

            var title = postImage
                .GetAttributeValue<string>("title");

            var customer = postImage
                .GetAttributeValue<EntityReference>("customerid");

            var priority = postImage
                .GetAttributeValue<OptionSetValue>("prioritycode");

            var createdOn = postImage
                .GetAttributeValue<DateTime?>("createdon");

            var customerName =
                customer?.Name ??
                customer?.Id.ToString() ??
                "Not available";

            var createdDate = createdOn.HasValue
                ? createdOn.Value.ToString("yyyy-MM-dd HH:mm")
                : "Not available";

            var note = new Entity("annotation");

            note["subject"] = "Case creation summary";

            note["objectid"] =
                new EntityReference("incident", caseId);

            note["notetext"] = string.Join(
                Environment.NewLine,
                new[]
                {
                    "Case created successfully.",
                    "",
                    $"Ticket number: {ticketNumber}",
                    $"Title: {title}",
                    $"Customer: {customerName}",
                    $"Priority: {GetPriorityLabel(priority)}",
                    $"Created on (UTC): {createdDate}",
                    $"Initiating user ID: {initiatingUserId}",
                    "",
                    "Generated automatically by the case plugin."
                });

            note["isdocument"] = false;

            var noteId = service.Create(note);

            tracingService.Trace(
                "Timeline note created successfully: {0}",
                noteId);
        }

        private static string GetPriorityLabel(
            OptionSetValue priority)
        {
            switch (priority?.Value)
            {
                case 1:
                    return "High";

                case 2:
                    return "Normal";

                case 3:
                    return "Low";

                default:
                    return "Not available";
            }
        }
    }
}
