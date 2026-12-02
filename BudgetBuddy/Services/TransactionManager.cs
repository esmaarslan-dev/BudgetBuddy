using BudgetBuddy.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Transactions;
using Transaction = BudgetBuddy.Models.Transaction;

namespace BudgetBuddy.Services
{
    public class TransactionManager
    {
        private List<Transaction> _transactions = new List<Transaction>();
        private int _nextId = 1;
        

        // Yeni kayıt ekler
        public void Add(string description, decimal amount, string category, TransactionType type)
        {
            Transaction t = new Transaction();
            t.Id = _nextId;
            t.Description = description;
            t.Amount = amount;
            t.Category = category;
            t.Type = type;
            t.Date = DateTime.Now;

            _transactions.Add(t);
            _nextId++;
        }

        // Tüm kayıtları döndürür
        public List<Transaction> GetAll()
        {
            return _transactions;
        }

        // Id'ye göre siler. Başarılıysa true döner.
        public bool Delete(int id)
        {
            for (int i = 0; i < _transactions.Count; i++)
            {
                if (_transactions[i].Id == id)
                {
                    _transactions.RemoveAt(i);
                    return true;
                }
            }
            return false;
        

        }

        // Belirtilen türün toplamını hesaplar.
        public decimal GetTotal(TransactionType type)
        {
            decimal total = 0;
            foreach (Transaction t in _transactions)
            {
                if (t.Type == type)
                {
                    total += t.Amount;
                }
            }
            return total;
        }
        

        // Bakiye = Gelir - Gider
        public decimal GetBalance()
        {
            return GetTotal(TransactionType.Income) - GetTotal(TransactionType.Expense);
        }
        
    }
}
