
using System;
using System.Collections.Generic;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace Dynamics365.Plugins.Repositories
{
    /// <summary>
    /// Centralizes Dataverse data access operations
    /// related to customer service cases.
    /// </summary>
    public sealed class CaseRepository
    {
        private const string CaseEntity = "incident";
        private const string TaskEntity = "task";

        private const int ActiveState = 0;
        private const int OpenTaskState = 0;
        private const int HighPriority = 1;

        private readonly IOrganizationService _service;

        public CaseRepository(IOrganizationService service)
        {
            _service = service
                ?? throw new ArgumentNullException(nameof(service));
        }

        /// <summary>
        /// Retrieves a case by its unique identifier.
        /// </summary>
        public Entity GetById(Guid caseId)
        {
            return _service.Retrieve(
                CaseEntity,
                caseId,
                new ColumnSet(
                    "ticketnumber",
                    "title",
                    "customerid",
                    "subjectid",
                    "prioritycode",
                    "ownerid",
                    "statecode",
                    "statuscode"));
        }

        /// <summary>
        /// Retrieves a case by its ticket number.
        /// </summary>
        public Entity GetByTicketNumber(string ticketNumber)
        {
            if (string.IsNullOrWhiteSpace(ticketNumber))
            {
                throw new ArgumentException(
                    "Ticket number is required.",
                    nameof(ticketNumber));
            }

            var query = new QueryExpression(CaseEntity)
            {
                ColumnSet = new ColumnSet(
                    "ticketnumber",
                    "title",
                    "customerid",
                    "statecode",
                    "statuscode"),

                TopCount = 1
            };

            query.Criteria.AddCondition(
                "ticketnumber",
                ConditionOperator.Equal,
                ticketNumber.Trim());

            return RetrieveFirstOrDefault(query);
        }

        /// <summary>
        /// Retrieves active cases associated with a customer.
        /// </summary>
        public IReadOnlyList<Entity> GetActiveCasesByCustomer(
            Guid customerId)
        {
            var query = new QueryExpression(CaseEntity)
            {
                ColumnSet = new ColumnSet(
                    "ticketnumber",
                    "title",
                    "prioritycode",
                    "createdon")
            };

            query.Criteria.AddCondition(
                "customerid",
                ConditionOperator.Equal,
                customerId);

            query.Criteria.AddCondition(
                "statecode",
                ConditionOperator.Equal,
                ActiveState);

            query.AddOrder(
                "createdon",
                OrderType.Descending);

            query.AddOrder(
                "incidentid",
                OrderType.Ascending);

            return RetrieveAll(query);
        }

        /// <summary>
        /// Finds an active case with the same customer
        /// and subject.
        /// </summary>
        public Entity FindDuplicateActiveCase(
            Guid customerId,
            Guid subjectId)
        {
            var query = new QueryExpression(CaseEntity)
            {
                ColumnSet = new ColumnSet(
                    "incidentid",
                    "ticketnumber"),

                TopCount = 1
            };

            query.Criteria.AddCondition(
                "customerid",
                ConditionOperator.Equal,
                customerId);

            query.Criteria.AddCondition(
                "subjectid",
                ConditionOperator.Equal,
                subjectId);

            query.Criteria.AddCondition(
                "statecode",
                ConditionOperator.Equal,
                ActiveState);

            query.AddOrder(
                "createdon",
                OrderType.Descending);

            return RetrieveFirstOrDefault(query);
        }

        /// <summary>
        /// Retrieves all open tasks related to a case.
        /// </summary>
        public IReadOnlyList<Entity> GetOpenTasks(Guid caseId)
        {
            var query = BuildOpenTasksQuery(caseId);

            query.AddOrder(
                "activityid",
                OrderType.Ascending);

            return RetrieveAll(query);
        }

        /// <summary>
        /// Retrieves the first open task related to a case.
        /// </summary>
        public Entity FindOpenTask(Guid caseId)
        {
            var query = BuildOpenTasksQuery(caseId);

            query.TopCount = 1;

            return RetrieveFirstOrDefault(query);
        }

        /// <summary>
        /// Checks whether a case has pending tasks.
        /// </summary>
        public bool HasOpenTasks(Guid caseId)
        {
            return FindOpenTask(caseId) != null;
        }

        /// <summary>
        /// Retrieves active high-priority cases.
        /// </summary>
        public IReadOnlyList<Entity> GetHighPriorityCases()
        {
            var query = new QueryExpression(CaseEntity)
            {
                ColumnSet = new ColumnSet(
                    "ticketnumber",
                    "title",
                    "ownerid",
                    "prioritycode",
                    "createdon")
            };

            query.Criteria.AddCondition(
                "prioritycode",
                ConditionOperator.Equal,
                HighPriority);

            query.Criteria.AddCondition(
                "statecode",
                ConditionOperator.Equal,
                ActiveState);

            query.AddOrder(
                "createdon",
                OrderType.Ascending);

            query.AddOrder(
                "incidentid",
                OrderType.Ascending);

            return RetrieveAll(query);
        }

        private static QueryExpression BuildOpenTasksQuery(
            Guid caseId)
        {
            var query = new QueryExpression(TaskEntity)
            {
                ColumnSet = new ColumnSet(
                    "activityid",
                    "subject",
                    "ownerid",
                    "scheduledend")
            };

            query.Criteria.AddCondition(
                "regardingobjectid",
                ConditionOperator.Equal,
                caseId);

            query.Criteria.AddCondition(
                "statecode",
                ConditionOperator.Equal,
                OpenTaskState);

            return query;
        }

        private Entity RetrieveFirstOrDefault(
            QueryExpression query)
        {
            var result = _service.RetrieveMultiple(query);

            return result.Entities.Count > 0
                ? result.Entities[0]
                : null;
        }

        /// <summary>
        /// Retrieves all matching records using
        /// Dataverse pagination.
        /// </summary>
        private IReadOnlyList<Entity> RetrieveAll(
            QueryExpression query)
        {
            var records = new List<Entity>();

            query.PageInfo = new PagingInfo
            {
                Count = 5000,
                PageNumber = 1,
                PagingCookie = null
            };

            while (true)
            {
                var result = _service.RetrieveMultiple(query);

                records.AddRange(result.Entities);

                if (!result.MoreRecords)
                {
                    break;
                }

                query.PageInfo.PageNumber++;
                query.PageInfo.PagingCookie =
                    result.PagingCookie;
            }

            return records.AsReadOnly();
        }
    }
}
