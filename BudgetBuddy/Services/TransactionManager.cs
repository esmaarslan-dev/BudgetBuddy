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
        private List<Transaction> _transactions;
        private int _nextId;
        private readonly FileStorage _storage;

        public TransactionManager(FileStorage storage)
        {
            _storage = storage;
            _transactions = _storage.Load();

            _nextId = 1;
            foreach (Transaction t in _transactions)
            {
                if (t.Id >= _nextId)
                {
                    _nextId = t.Id + 1;
                }
            }
        }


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
            _storage.Save(_transactions);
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
                    _storage.Save(_transactions);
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



        // Kategoriye göre filtreler.
        public List<Transaction> FilterByCategory(string category)
        {
            List<Transaction> result = new List<Transaction>();
            foreach (Transaction t in _transactions)
            {
                if (t.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(t);
                }
            }
            return result;
        }

        // Türe Göre (gelir/gider) filtreler.
        public List<Transaction> FilterByType(TransactionType type)
        {
            List<Transaction> result = new List<Transaction>();
            foreach (Transaction t in _transactions)
            {
                if (t.Type == type)
                {
                    result.Add(t);
                }

            }
            return result;
        }

        // Açıklamada kelime arar.
        public List<Transaction> SearchByDescription(string keyword)
        {
            List<Transaction> result = new List<Transaction>();
            foreach (Transaction t in _transactions)
            {
                if (t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(t);
                }
            }
            return result;
        }


        // Kategorilere göre toplam tutarları hesaplar.
        public Dictionary<string, decimal> GetCategoryTotals(TransactionType type)
        {
            Dictionary<string, decimal> totals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (Transaction t in _transactions)
            {
                if (t.Type != type)
                {
                    continue;  // Bu kaydı atla, sıradakine geç.
                }


                string key = string.IsNullOrWhiteSpace(t.Category) ? "Kategorisiz" : t.Category.Trim();


                if (totals.ContainsKey(key))
                {
                    totals[key] += t.Amount;    // Kategori varsa üstüne ekle.
                }
                else
                {
                    totals[key] = t.Amount;     // Yoksa yeni kategori aç.
                }

            }
            return totals;

        }

        public decimal GetExpenseForCategory(string category)
        {
            Dictionary<string, decimal> totals = GetCategoryTotals(TransactionType.Expense);

            if (totals.TryGetValue(category.Trim(), out decimal amount))
            {
                return amount;
            }

            return 0;
        }
    }      
}
    

        




    