using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;


namespace Shop
{
    internal class ReturnRequest
    {
        private string productName;
        private decimal price;
        
        private ReturnReason reason;
        private int daysSincePurchase;
        decimal? manualRefund;

        public ReturnRequest(string productName, decimal price, ReturnReason reason, int daysSincePurchase)
        {
            this.productName = productName;
            this.price = price;
            this.reason = reason;
            this.daysSincePurchase = daysSincePurchase;
        }

        public decimal GetRefund()
        {
            if (this.reason == ReturnReason.ChangedMind)
                if (daysSincePurchase > 14)
                    return 0;

            return reason switch
            {
                ReturnReason.Defective => this.price,
                ReturnReason.WrongItem => this.price + 70,
                ReturnReason.ChangedMind => this.price,
                _ => throw new InvalidOperationException("Невідома причина повернення")
            };
        }

        public void SetManualRefund(decimal amount)
        {
            if (amount < 0 || amount > this.price)
                throw new ArgumentOutOfRangeException(nameof(amount));
            this.manualRefund = amount;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"{this.productName}, причина {this.reason}, {this.daysSincePurchase} дн. — до повернення {GetFinalRefund()} грн {((manualRefund == null) ? "" : "(змінено менеджером)")}");
        }
        decimal GetFinalRefund() => this.manualRefund ?? GetRefund();
    }
}
