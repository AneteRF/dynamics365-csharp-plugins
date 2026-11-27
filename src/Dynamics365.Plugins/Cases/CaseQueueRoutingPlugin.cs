
using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Crm.Sdk.Messages;
using Dynamics365.Plugins.Core;

namespace Dynamics365.Plugins.Cases
{
    /// <summary>
    /// Automatically routes customer service cases
    /// to queues based on their priority.
    /// </summary>
    public sealed class CaseQueueRoutingPlugin : BasePlugin
    {
        private const int HighPriority = 1;
        private const int LowPriority = 3;
        private const int ActiveState = 0;

        private const string CriticalQueue =
            "Critical Support";

        private const string StandardQueue =
            "General Support";

        private const string LowPriorityQueue =
            "Backoffice Support";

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

            var queueName = ResolveQueueName(priority);

            tracingService.Trace(
                "Routing case {0} to queue: {1}",
                caseId,
                queueName);

            var queueId = FindQueueId(
                service,
                queueName);

            RouteCaseToQueue(
                service,
                tracingService,
                caseId,
                queueId);
        }

        private static string ResolveQueueName(
            OptionSetValue priority)
        {
            switch (priority?.Value)
            {
                case HighPriority:
                    return CriticalQueue;

                case LowPriority:
                    return LowPriorityQueue;

                default:
                    return StandardQueue;
            }
        }

        private static Guid FindQueueId(
            IOrganizationService service,
            string queueName)
        {
            var query = new QueryExpression("queue")
            {
                ColumnSet = new ColumnSet("queueid"),

                TopCount = 2,

                Criteria = new FilterExpression(
                    LogicalOperator.And)
            };

            query.Criteria.AddCondition(
                "name",
                ConditionOperator.Equal,
                queueName);

            query.Criteria.AddCondition(
                "statecode",
                ConditionOperator.Equal,
                ActiveState);

            var result = service.RetrieveMultiple(query);

            if (result.Entities.Count == 0)
            {
                throw new InvalidPluginExecutionException(
                    $"Active queue '{queueName}' was not found.");
            }

            if (result.Entities.Count > 1)
            {
                throw new InvalidPluginExecutionException(
                    $"Multiple active queues named '{queueName}' " +
                    "were found. Review the routing configuration.");
            }

            return result.Entities[0].Id;
        }

        private static void RouteCaseToQueue(
            IOrganizationService service,
            ITracingService tracingService,
            Guid caseId,
            Guid queueId)
        {
            var request = new AddToQueueRequest
            {
                Target = new EntityReference(
                    "incident",
                    caseId),

                DestinationQueueId = queueId
            };

            var response =
                (AddToQueueResponse)service.Execute(request);

            tracingService.Trace(
                "Case routed successfully. " +
                "Case ID: {0} | Queue ID: {1} | Queue Item ID: {2}",
                caseId,
                queueId,
                response.QueueItemId);
        }
    }
}
