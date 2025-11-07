using Microsoft.Azure.Cosmos;
using RingCentralWebhookDemo.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Container = Microsoft.Azure.Cosmos.Container;

namespace RingCentralWebhookDemo.Services
{
    public static class FaxRepository
    {
        private static readonly CosmosClient cosmosClient;
        private static readonly Container container;

        static FaxRepository()
        {
            var conn = Environment.GetEnvironmentVariable("CosmosDbConnectionString");
            cosmosClient = new CosmosClient(conn);
            container = cosmosClient.GetContainer(
                Environment.GetEnvironmentVariable("CosmosDbDatabaseId"),
                Environment.GetEnvironmentVariable("CosmosDbContainerId"));
        }

        public static async Task<bool> AlreadyProcessedAsync(string faxId)
        {
            try
            {
                await container.ReadItemAsync<FaxLog>(faxId, new PartitionKey(faxId));
                return true;
            }
            catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }
        }

        public static async Task MarkAsProcessedAsync(string faxId, string source)
        {
            var log = new FaxLog
            {
                id = faxId,
                faxId = faxId,
                processedAt = DateTime.UtcNow,
                source = source
            };
            await container.CreateItemAsync(log, new PartitionKey(faxId));
        }
    }
}
