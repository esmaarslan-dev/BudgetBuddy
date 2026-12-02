using System;
using System.Collections.Generic;
using System.Text;

namespace BudgetBuddy.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string Description { get; set; } = "";
        public decimal Amount { get; set; }
        public string Category { get; set; } = "";
        public TransactionType Type { get; set; }
        public DateTime Date { get; set; }
    }
    
    }

