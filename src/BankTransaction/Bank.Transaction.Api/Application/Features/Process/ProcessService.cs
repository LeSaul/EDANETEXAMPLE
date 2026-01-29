using Bank.Transaction.Api.Application.Database;
using Bank.Transaction.Api.Application.External.ServiceBusSender;
using Bank.Transaction.Api.Domain.Constants;
using Bank.Transaction.Api.Domain.Entities.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Newtonsoft.Json;

namespace Bank.Transaction.Api.Application.Features.Process
{
    public class ProcessService : IProcessService
    {
        private readonly IDatabaseService _databaseService;
        private readonly IServiceBusSenderService _serviceBusSenderService;

        public ProcessService(IDatabaseService databaseService, IServiceBusSenderService serviceBusSenderService)
        {
            _databaseService = databaseService;
            _serviceBusSenderService = serviceBusSenderService;
        }

        public async Task Execute(string message, string subscription)
        {
            switch (subscription)
            {
                case ReceivedSubscriptionsConstants.TRANSACTION_INITIATED:
                    await TransactionInitiated(message);
                    break;
                case ReceivedSubscriptionsConstants.BALANCE_CONFIRMED:
                    await BalanceConfirmed(message);
                    break;
                case ReceivedSubscriptionsConstants.BALANCE_FAILED:
                    await BalanceFailed(message);
                    break;
                case ReceivedSubscriptionsConstants.TRANSFER_FAILED:
                    await TrasnferFailed(message);
                    break;
                case ReceivedSubscriptionsConstants.TRANSFER_CONFIRMED:
                    await TransferConfirmed(message);
                    break;
            }
        }

        private async Task TransactionInitiated(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message) ?? throw new InvalidOperationException("Error");

            entity.CurrentState = CurrentStateConstants.PENDING;

            var saveEntity = await ProcessDatabase(entity);

            if (saveEntity.Id != 0)
            {
                var eventModel = new
                {
                    saveEntity.CorrelationId,
                    saveEntity.CustomerId
                };

                await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.BALANCE_INITIATED);

            }
            else
            {
                var eventModel = new
                {
                    saveEntity.CorrelationId,
                    saveEntity.CustomerId
                };

                await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.TRANSACTION_FAILED);
            }
        }

        private async Task BalanceConfirmed(string message)
        {
            throw new NotImplementedException();
        }

        private async Task BalanceFailed(string message)
        {
            throw new NotImplementedException();
        }

        private async Task TrasnferFailed(string message)
        {
            throw new NotImplementedException();
        }

        private async Task TransferConfirmed(string message)
        {
            throw new NotImplementedException();
        }

        public async Task<TransactionEntity> ProcessDatabase(TransactionEntity entity)
        {
            var existEntity = await _databaseService.Transaction.FirstOrDefaultAsync( x => x.CorrelationId == entity.CorrelationId);

            if (existEntity == null) {

                entity.TransactionDate = DateTime.UtcNow;
                await _databaseService.Transaction.AddAsync(entity);
                await _databaseService.SaveAsync();

                return entity;
            }
            else
            {
                existEntity.TransactionDate = DateTime.UtcNow;
                existEntity.CurrentState = entity.CurrentState;
                _databaseService.Transaction.Update(existEntity);
                await _databaseService.SaveAsync();

                return existEntity;
            }
        }
    }
}
