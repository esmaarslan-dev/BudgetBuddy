using System.Text;
using BudgetBuddy.Models;
using BudgetBuddy.Services;

namespace BudgetBuddy;

class Program
{
    static TransactionManager manager = new TransactionManager(new FileStorage("transactions.json"));

    static BudgetManager budget = new BudgetManager(Path.Combine(AppContext.BaseDirectory, "limits.json"));

    static CsvExporter exporter = new CsvExporter();

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8; // Türkçe karakterler ve ₺ için
        bool running = true;

        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddTransaction();
                    break;
                case "2":
                    ListTransactions();
                    break;
                case "3":
                    DeleteTransaction();
                    break;
                case "4":
                    ShowSummary();
                    break;
                case "5":
                    FilterByCategory();
                    break;
                case "6":
                    FilterByType();
                    break;
                case "7":
                    SearchTransactions();
                    break;
                case "8":
                    ShowCategoryReport();
                    break;
                case "9":
                    SetBudgetLimit();
                    break;
                case "10":
                    ShowBudgetStatus();
                    break;
                case "11":
                    ExportToCsv();
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Görüşmek üzere!");
                    break;
                default:
                    Console.WriteLine("Geçersiz seçim, tekrar deneyiniz. ");
                    break;
            }
        }
        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== $ BudgetBuddy ===");
            Console.WriteLine("1 - Kayıt ekle");
            Console.WriteLine("2 - Kayıtları listele");
            Console.WriteLine("3 - Kayıt sil");
            Console.WriteLine("4 - Özet / Bakiye");
            Console.WriteLine("5 - Kategoriye göre listele");
            Console.WriteLine("6 - Türe göre listele (Gelir/Gider)");
            Console.WriteLine("7 - Açıklamada ara");
            Console.WriteLine("8 - Kategori raporu");
            Console.WriteLine("9 - Kategori limiti belirle");
            Console.WriteLine("10 - Bütçe durumu");
            Console.WriteLine("11 - CSV'ye aktar");
            Console.WriteLine("0 - Çıkış");
            Console.WriteLine("Seçiminiz: ");
        }

        static void AddTransaction()
        {
            Console.Write("Tür (1: Gelir, 2: Gider): ");
            string typeInput = Console.ReadLine() ?? "";
            TransactionType type;

            if (typeInput == "1")
                type = TransactionType.Income;
            else if (typeInput == "2")
                type = TransactionType.Expense;
            else
            {
                Console.WriteLine("Geçersiz tür.");
                return;
            }

            Console.Write("Açıklama: ");
            string description = Console.ReadLine() ?? "";


            Console.Write("Kategori (Market, Fatura, Maaş...): ");
            string category = Console.ReadLine() ?? "";


            Console.Write("Tutar: ");
            string amountInput = Console.ReadLine() ?? "";

            if (!decimal.TryParse(amountInput, out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Geçersiz tutar! Pozitif bir sayı girin.");
                return;
            }

            manager.Add(description, amount, category, type);
            Console.WriteLine("Kayıt eklendi.");
        }
        static void ListTransactions()
        {
            PrintTransactions(manager.GetAll());
        }

        // Verilen listeyi tablo halinde yazdırır.
        static void PrintTransactions(List<Transaction> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Gösterilecek kayıt bulunamadı.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Id | Tarih      | Tür    | Kategori   | Tutar    | Açıklama");
            Console.WriteLine("-------------------------------------------------------------");

            foreach (Transaction t in list)
            {
                string typeText = t.Type == TransactionType.Income ? "Gelir" : "Gider";
                Console.WriteLine($"{t.Id,-2} | {t.Date:dd.MM.yyyy} | {typeText,-6} | {t.Category,-10} | {t.Amount,9:N2} | {t.Description}");
            }
        }

        static void DeleteTransaction()
        {
            Console.Write("Silinecek kaydın Id'si: ");
            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out int id))
            {
                Console.WriteLine("Geçersiz Id.");
                return;
            }

            if (manager.Delete(id))
                Console.WriteLine("Kayıt silindi.");
            else
                Console.WriteLine("Bu Id'ye sahip kayıt Bulunamadı.");
        }

        static void ShowSummary()
        {
            Console.WriteLine();
            Console.WriteLine($"Toplam Gelir : {manager.GetTotal(TransactionType.Income):N2} ₺");
            Console.WriteLine($"Toplam Gider : {manager.GetTotal(TransactionType.Expense):N2} ₺");
            Console.WriteLine($"Bakiye       : {manager.GetBalance(): N2} ₺");
        }
        static void FilterByCategory()
        {
            Console.Write("Kategori: ");
            string category = Console.ReadLine() ?? "";
            PrintTransactions(manager.FilterByCategory(category));
        }

        static void FilterByType()
        {
            Console.Write("Tür (1: Gelir, 2: Gider): ");
            string input = Console.ReadLine() ?? "";

            if (input == "1")
                PrintTransactions(manager.FilterByType(TransactionType.Income));
            else if (input == "2")
                PrintTransactions(manager.FilterByType(TransactionType.Expense));
            else
                Console.WriteLine("Geçersiz tür.");
        }

        static void SearchTransactions()
        {
            Console.Write("Aranacak kelime: ");
            string keyword = Console.ReadLine() ?? "";

            if (keyword.Trim() == "")
            {
                Console.WriteLine("Boş kelime aranamaz.");
                return;
            }

            PrintTransactions(manager.SearchByDescription(keyword));
        }


        static void ShowCategoryReport()
        {
            Console.Write("Rapor türü (1: Gelir, 2: Gider): ");
            string input = Console.ReadLine() ?? "";

            TransactionType type;
            if (input == "1")
                type = TransactionType.Income;
            else if (input == "2")
                type = TransactionType.Expense;
            else
            {
                Console.WriteLine("Geçersiz tür.");
                return;
            }

            Dictionary<string, decimal> totals = manager.GetCategoryTotals(type);

            if (totals.Count == 0)
            {
                Console.WriteLine("Bu türde kayıt yok.");
                return;
            }

            decimal grandTotal = manager.GetTotal(type);

            Console.WriteLine();
            Console.WriteLine("Kategori    |      Toplam | Oran");
            Console.WriteLine("------------------------------------------------");

            foreach (KeyValuePair<string, decimal> item in totals.OrderByDescending(x => x.Value))
            {
                decimal percent = item.Value / grandTotal * 100;
                string bar = new string('#', (int)(percent / 5));
                Console.WriteLine($"{item.Key,-12} | {item.Value,10:N2} ₺ | %{percent,5:N1} {bar}");
            }

            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($"{"TOPLAM",-12} | {grandTotal,10:N2} ₺");
        }

        static void SetBudgetLimit()
        {
            Console.Write("Kategori: ");
            string category = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(category))
            {
                Console.WriteLine("Kategori boş olamaz.");
                return;
            }

            Console.Write("Aylık limit: ");
            string input = Console.ReadLine() ?? "";

            if (!decimal.TryParse(input, out decimal limit) || limit <= 0)
            {
                Console.WriteLine("Geçersiz limit! Pozitif bir sayı giriniz.");
                return;
            }

            budget.SetLimit(category, limit);
            Console.WriteLine($"✅{category} için limit {limit:N2} ₺ olarak ayarlandı.");
        }
    }

        static void ShowBudgetStatus()
        {
            Dictionary<string, decimal> limits = budget.GetAllLimits();

            if (limits.Count == 0)
            {
                Console.WriteLine("Henüz limit belirlenemedi. Önce 9 numaralı seçeneği kullanın.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("=== Bütçe Durumu ===");

            foreach (KeyValuePair<string, decimal> item in limits)
            {
                decimal spent = manager.GetExpenseForCategory(item.Key);
                decimal percent = spent / item.Value * 100;

                if (percent >= 100)
                {
                    Console.WriteLine($"🚨 {item.Key} limiti aşıldı! ({spent:N2} / {item.Value:N2} ₺)");
                }
                else if (percent >= 80)
                {
                    Console.WriteLine($"⚠️ {item.Key} bütçenin %{percent:N0}'ine ulaştı. ({spent:N2} / {item.Value:N2} ₺)");
                }
                else
                {
                    Console.WriteLine($"✅ {item.Key}: %{percent:N0} ({spent:N2} / {item.Value:N2} ₺)");
                }
            }
        }
            static void ExportToCsv()
            {
                List<Transaction> list = manager.GetAll();

                if (list.Count == 0)
                {
                    Console.WriteLine("Aktarılacak kayıt yok.");
                    return;
                }

                string path = Path.Combine(AppContext.BaseDirectory, "transactions.csv");

                if (exporter.Export(list, path))
                {
                    Console.WriteLine($"✅ {list.Count} kayıt aktarıldı.");
                    Console.WriteLine($"📁 Dosya: {path}");
                }
            }
        }
    




            
        
    


            

        
            

    
    

    

    

    

