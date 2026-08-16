using System;
using Lumbre.Game.Domain.Events;
using Lumbre.Game.Domain.Persistence;

namespace Lumbre.Game.Domain.Economy
{
    public enum GoldOperationCode
    {
        Added = 0,
        Spent = 1,
        InvalidAmount = 2,
        InsufficientFunds = 3
    }

    public readonly struct GoldOperationResult
    {
        private GoldOperationResult(GoldOperationCode code, int amount, int balance)
        {
            Code = code;
            Amount = amount;
            Balance = balance;
        }

        public GoldOperationCode Code { get; }
        public int Amount { get; }
        public int Balance { get; }
        public bool Succeeded => Code == GoldOperationCode.Added || Code == GoldOperationCode.Spent;

        public static GoldOperationResult Success(GoldOperationCode code, int amount, int balance)
        {
            return new GoldOperationResult(code, amount, balance);
        }

        public static GoldOperationResult Failure(GoldOperationCode code, int balance)
        {
            return new GoldOperationResult(code, 0, balance);
        }
    }

    public readonly struct GoldChangedEvent : IDomainEvent
    {
        public GoldChangedEvent(int amount, int balance, string sourceId, bool spent)
        {
            Amount = amount;
            Balance = balance;
            SourceId = sourceId ?? string.Empty;
            Spent = spent;
        }

        public int Amount { get; }
        public int Balance { get; }
        public string SourceId { get; }
        public bool Spent { get; }
    }

    public sealed class GoldWalletModel
    {
        public int Balance { get; private set; }

        public GoldOperationResult TryAdd(int amount, string sourceId)
        {
            if (amount <= 0)
            {
                return GoldOperationResult.Failure(GoldOperationCode.InvalidAmount, Balance);
            }

            Balance = checked(Balance + amount);
            return GoldOperationResult.Success(GoldOperationCode.Added, amount, Balance);
        }

        public GoldOperationResult TrySpend(int amount, string sourceId)
        {
            if (amount <= 0)
            {
                return GoldOperationResult.Failure(GoldOperationCode.InvalidAmount, Balance);
            }

            if (amount > Balance)
            {
                return GoldOperationResult.Failure(GoldOperationCode.InsufficientFunds, Balance);
            }

            Balance -= amount;
            return GoldOperationResult.Success(GoldOperationCode.Spent, amount, Balance);
        }

        public GoldPersistenceData Capture()
        {
            return new GoldPersistenceData { Balance = Balance };
        }

        public void Restore(GoldPersistenceData data)
        {
            Balance = Math.Max(0, data?.Balance ?? 0);
        }

        public void Reset()
        {
            Balance = 0;
        }
    }
}
