
using System;
using Microsoft.Xrm.Sdk;

namespace Dynamics365.Plugins.Core
{
    /// <summary>
    /// Provides reusable access to Dataverse plugin
    /// execution context and entity images.
    /// </summary>
    public sealed class PluginContext
    {
        private readonly IPluginExecutionContext _context;

        public PluginContext(IPluginExecutionContext context)
        {
            _context = context
                ?? throw new ArgumentNullException(nameof(context));
        }

        public string MessageName => _context.MessageName;

        public string EntityName => _context.PrimaryEntityName;

        public Guid EntityId => _context.PrimaryEntityId;

        public Guid UserId => _context.UserId;

        public Guid InitiatingUserId => _context.InitiatingUserId;

        public Guid CorrelationId => _context.CorrelationId;

        public int Stage => _context.Stage;

        public int Depth => _context.Depth;

        public bool IsInTransaction => _context.IsInTransaction;

        public bool IsCreate =>
            string.Equals(
                MessageName,
                "Create",
                StringComparison.OrdinalIgnoreCase);

        public bool IsUpdate =>
            string.Equals(
                MessageName,
                "Update",
                StringComparison.OrdinalIgnoreCase);

        public bool IsDelete =>
            string.Equals(
                MessageName,
                "Delete",
                StringComparison.OrdinalIgnoreCase);

        public bool IsPreValidation => Stage == 10;

        public bool IsPreOperation => Stage == 20;

        public bool IsPostOperation => Stage == 40;

        /// <summary>
        /// Retrieves the target entity from input parameters.
        /// </summary>
        public Entity GetTarget()
        {
            if (_context.InputParameters.Contains("Target"))
            {
                return _context.InputParameters["Target"] as Entity;
            }

            return null;
        }

        /// <summary>
        /// Retrieves the target reference for messages
        /// such as Delete.
        /// </summary>
        public EntityReference GetTargetReference()
        {
            if (_context.InputParameters.Contains("Target"))
            {
                return _context.InputParameters["Target"]
                    as EntityReference;
            }

            return null;
        }

        /// <summary>
        /// Retrieves a registered pre-operation image.
        /// </summary>
        public Entity GetPreImage(string alias = "PreImage")
        {
            return _context.PreEntityImages.Contains(alias)
                ? _context.PreEntityImages[alias]
                : null;
        }

        /// <summary>
        /// Retrieves a registered post-operation image.
        /// </summary>
        public Entity GetPostImage(string alias = "PostImage")
        {
            return _context.PostEntityImages.Contains(alias)
                ? _context.PostEntityImages[alias]
                : null;
        }

        /// <summary>
        /// Retrieves an attribute from the target,
        /// falling back to the pre-image when necessary.
        /// </summary>
        public T GetAttributeValue<T>(
            string attributeName,
            string preImageAlias = "PreImage")
        {
            var target = GetTarget();

            if (target != null && target.Contains(attributeName))
            {
                return target.GetAttributeValue<T>(attributeName);
            }

            var preImage = GetPreImage(preImageAlias);

            if (preImage != null &&
                preImage.Contains(attributeName))
            {
                return preImage.GetAttributeValue<T>(attributeName);
            }

            return default(T);
        }

        /// <summary>
        /// Determines whether an attribute was included
        /// in the current operation.
        /// </summary>
        public bool HasAttribute(string attributeName)
        {
            var target = GetTarget();

            return target != null &&
                   target.Contains(attributeName);
        }
    }
}
