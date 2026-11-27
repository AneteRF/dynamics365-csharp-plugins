
using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Dynamics365.Plugins.Core;

namespace Dynamics365.Plugins.Cases
{
    /// <summary>
    /// Prevents case resolution when related tasks
    /// are still open.
    /// </summary>
    public sealed class CaseResolutionValidationPlugin : BasePlugin
    {
        private const int OpenTaskState = 0;

        protected override void ExecutePlugin(
            IPluginExecutionContext context,
            IOrganizationService service,
            ITracingService tracingService)
        {
            var pluginContext = new PluginContext(context);

            if (!string.Equals(
                    context.MessageName,
                    "CloseIncident",
                    StringComparison.OrdinalIgnoreCase) ||
                !pluginContext.IsPreValidation)
            {
                return;
            }

            tracingService.Trace(
                "Starting case resolution validation.");

            var caseReference = GetCaseReference(context);

            if (caseReference == null ||
                caseReference.Id == Guid.Empty)
            {
                throw new InvalidPluginExecutionException(
                    "Unable to identify the case being resolved.");
            }

            var openTask = FindOpenTask(
                service,
                caseReference.Id);

            if (openTask != null)
            {
                var taskSubject = openTask
                    .GetAttributeValue<string>("subject");

                tracingService.Trace(
                    "Case resolution blocked. " +
                    "Case ID: {0} | Open task ID: {1}",
                    caseReference.Id,
                    openTask.Id);

                throw new InvalidPluginExecutionException(
                    "This case cannot be resolved because " +
                    "there are pending tasks. " +
                    $"Open task: {taskSubject}. " +
                    "Complete or cancel all pending tasks " +
                    "before resolving the case.");
            }

            tracingService.Trace(
                "Case resolution validation completed. " +
                "No open tasks found.");
        }

        private static EntityReference GetCaseReference(
            IPluginExecutionContext context)
        {
            if (!context.InputParameters.Contains(
                    "IncidentResolution"))
            {
                return null;
            }

            var resolution = context
                .InputParameters["IncidentResolution"] as Entity;

            if (resolution == null ||
                resolution.LogicalName != "incidentresolution")
            {
                return null;
            }

            return resolution
                .GetAttributeValue<EntityReference>("incidentid");
        }

        private static Entity FindOpenTask(
            IOrganizationService service,
            Guid caseId)
        {
            var query = new QueryExpression("task")
            {
                ColumnSet = new ColumnSet(
                    "activityid",
                    "subject"),

                TopCount = 1,

                Criteria = new FilterExpression(
                    LogicalOperator.And)
            };

            query.Criteria.AddCondition(
                "regardingobjectid",
                ConditionOperator.Equal,
                caseId);

            query.Criteria.AddCondition(
                "statecode",
                ConditionOperator.Equal,
                OpenTaskState);

            var result = service.RetrieveMultiple(query);

            return result.Entities.Count > 0
                ? result.Entities[0]
                : null;
        }
    }
}
