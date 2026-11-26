
using System;
using Microsoft.Xrm.Sdk;

namespace Dynamics365.Plugins.Core
{
    /// <summary>
    /// Provides a reusable base implementation for
    /// Microsoft Dataverse plugins.
    /// </summary>
    public abstract class BasePlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            if (serviceProvider == null)
            {
                throw new ArgumentNullException(
                    nameof(serviceProvider));
            }

            var tracingService =
                (ITracingService)serviceProvider.GetService(
                    typeof(ITracingService));

            var context =
                (IPluginExecutionContext)serviceProvider.GetService(
                    typeof(IPluginExecutionContext));

            var serviceFactory =
                (IOrganizationServiceFactory)serviceProvider.GetService(
                    typeof(IOrganizationServiceFactory));

            var organizationService =
                serviceFactory.CreateOrganizationService(
                    context.UserId);

            string pluginName = GetType().Name;

            try
            {
                tracingService.Trace(
                    "Starting plugin: {0}", pluginName);

                tracingService.Trace(
                    "Message: {0} | Entity: {1} | Stage: {2} | Depth: {3}",
                    context.MessageName,
                    context.PrimaryEntityName,
                    context.Stage,
                    context.Depth);

                tracingService.Trace(
                    "Correlation ID: {0}",
                    context.CorrelationId);

                ExecutePlugin(
                    context,
                    organizationService,
                    tracingService);
            }
            catch (InvalidPluginExecutionException ex)
            {
                tracingService.Trace(
                    "Business validation error: {0}",
                    ex.ToString());

                throw;
            }
            catch (Exception ex)
            {
                tracingService.Trace(
                    "Unexpected plugin error: {0}",
                    ex.ToString());

                throw new InvalidPluginExecutionException(
                    "An unexpected error occurred while executing " +
                    pluginName + ".",
                    ex);
            }
            finally
            {
                tracingService.Trace(
                    "Finished plugin: {0}", pluginName);
            }
        }

        /// <summary>
        /// Executes the business logic implemented
        /// by the derived plugin.
        /// </summary>
        protected abstract void ExecutePlugin(
            IPluginExecutionContext context,
            IOrganizationService service,
            ITracingService tracingService);
    }
}
