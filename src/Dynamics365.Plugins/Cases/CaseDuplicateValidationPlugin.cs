
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Dynamics365.Plugins.Core;

namespace Dynamics365.Plugins.Cases
{
    /// <summary>
    /// Prevents the creation of duplicate active cases
    /// for the same customer and subject.
    /// </summary>
    public sealed class CaseDuplicateValidationPlugin : BasePlugin
    {
        private const int ActiveState = 0;

        protected override void ExecutePlugin(
            IPluginExecutionContext context,
            IOrganizationService service,
            ITracingService tracingService)
        {
            var pluginContext = new PluginContext(context);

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

            var customer = target
                .GetAttributeValue<EntityReference>("customerid");

            var subject = target
                .GetAttributeValue<EntityReference>("subjectid");

            if (customer == null || subject == null)
            {
                tracingService.Trace(
                    "Duplicate validation skipped: missing customer or subject.");

                return;
            }

            tracingService.Trace(
                "Starting duplicate case validation.");

            var duplicate = FindDuplicateCase(
                service,
                customer,
                subject);

            if (duplicate != null)
            {
                var ticketNumber = duplicate
                    .GetAttributeValue<string>("ticketnumber");

                tracingService.Trace(
                    "Duplicate active case found: {0}",
                    duplicate.Id);

                throw new InvalidPluginExecutionException(
                    "An active case already exists for this " +
                    "customer and subject. Existing case: " +
                    ticketNumber +
                    ". Review the existing case before continuing.");
            }

            tracingService.Trace(
                "No duplicate active cases found.");
        }

        private static Entity FindDuplicateCase(
            IOrganizationService service,
            EntityReference customer,
            EntityReference subject)
        {
            var query = new QueryExpression("incident")
            {
                ColumnSet = new ColumnSet(
                    "incidentid",
                    "ticketnumber"),

                TopCount = 1,

                Criteria = new FilterExpression(
                    LogicalOperator.And)
            };

            query.Criteria.AddCondition(
                "customerid",
                ConditionOperator.Equal,
                customer.Id);

            query.Criteria.AddCondition(
                "subjectid",
                ConditionOperator.Equal,
                subject.Id);

            query.Criteria.AddCondition(
                "statecode",
                ConditionOperator.Equal,
                ActiveState);

            query.AddOrder(
                "createdon",
                OrderType.Descending);

            var result = service.RetrieveMultiple(query);

            return result.Entities.Count > 0
                ? result.Entities[0]
                : null;
        }
    }
}
