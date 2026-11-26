
using System;
using Microsoft.Xrm.Sdk;
using Dynamics365.Plugins.Core;

namespace Dynamics365.Plugins.Cases
{
    /// <summary>
    /// Validates required business information before
    /// creating a customer service case.
    /// </summary>
    public sealed class CasePreValidationPlugin : BasePlugin
    {
        protected override void ExecutePlugin(
            IPluginExecutionContext context,
            IOrganizationService service,
            ITracingService tracingService)
        {
            var pluginContext = new PluginContext(context);

            // Validate the execution context.
            if (!pluginContext.IsCreate ||
                !pluginContext.IsPreValidation ||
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
                "Starting case business validation.");

            ValidateTitle(target);
            ValidateCustomer(target);
            ValidateSubject(target);
            ValidateDescription(target);

            tracingService.Trace(
                "Case business validation completed successfully.");
        }

        private static void ValidateTitle(Entity target)
        {
            var title = target.GetAttributeValue<string>("title");

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new InvalidPluginExecutionException(
                    "The case title is required.");
            }
        }

        private static void ValidateCustomer(Entity target)
        {
            var customer = target
                .GetAttributeValue<EntityReference>("customerid");

            if (customer == null || customer.Id == Guid.Empty)
            {
                throw new InvalidPluginExecutionException(
                    "A customer must be associated with the case.");
            }
        }

        private static void ValidateSubject(Entity target)
        {
            var subject = target
                .GetAttributeValue<EntityReference>("subjectid");

            if (subject == null || subject.Id == Guid.Empty)
            {
                throw new InvalidPluginExecutionException(
                    "Select a subject before creating the case.");
            }
        }

        private static void ValidateDescription(Entity target)
        {
            var description = target
                .GetAttributeValue<string>("description");

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new InvalidPluginExecutionException(
                    "Provide a description of the customer request.");
            }

            if (description.Trim().Length < 20)
            {
                throw new InvalidPluginExecutionException(
                    "The case description must contain " +
                    "at least 20 characters.");
            }
        }
    }
}
