// Facade/PhoneShopFacade.cs - Facade Pattern
using System;
using System.Collections.Generic;
using PhoneShopManagement.Models;
using PhoneShopManagement.Repository;
using PhoneShopManagement.Strategy;
using PhoneShopManagement.Observer;

namespace PhoneShopManagement.Facade
{
    public class PhoneShopFacade
    {
        private PhoneRepository _phoneRepo;
        private SaleRepository _saleRepo;
        private InstallmentRepository _installmentRepo;
        private ImportRepository _importRepo;
        private InventorySubject _inventorySubject;

        public PhoneShopFacade()
        {
            _phoneRepo = new PhoneRepository();
            _saleRepo = new SaleRepository();
            _installmentRepo = new InstallmentRepository();
            _importRepo = new ImportRepository();
            _inventorySubject = new InventorySubject();

            // Attach observers
            _inventorySubject.Attach(new NotificationObserver("System"));
            _inventorySubject.Attach(new LogObserver("inventory_log.txt"));
        }

        // Phone Management
        public List<Phone> GetAllPhones()
        {
            return _phoneRepo.GetAll();
        }

        public Phone GetPhone(int phoneId)
        {
            return _phoneRepo.GetById(phoneId);
        }

        public bool AddPhone(Phone phone)
        {
            phone.ImportDate = DateTime.Now;
            return _phoneRepo.Add(phone);
        }

        public bool UpdatePhone(Phone phone)
        {
            return _phoneRepo.Update(phone);
        }

        public bool DeletePhone(int phoneId)
        {
            return _phoneRepo.Delete(phoneId);
        }

        // Sale Processing with Payment Strategy
        public bool ProcessSale(Sale sale, IPaymentStrategy paymentStrategy)
        {
            try
            {
                // Check stock availability
                Phone phone = _phoneRepo.GetById(sale.PhoneId);
                if (phone == null || phone.StockQuantity < sale.Quantity)
                {
                    throw new Exception("Insufficient stock");
                }

                // Calculate total with payment strategy
                PaymentContext context = new PaymentContext();
                context.SetStrategy(paymentStrategy);

                decimal baseAmount = phone.Price * sale.Quantity;
                sale.TotalAmount = context.ExecuteStrategy(baseAmount);
                sale.PaymentType = context.GetPaymentType();
                sale.SaleDate = DateTime.Now;

                // Add sale
                if (_saleRepo.Add(sale))
                {
                    // Update stock
                    _phoneRepo.UpdateStock(sale.PhoneId, -sale.Quantity);

                    // Check and notify if low stock
                    phone = _phoneRepo.GetById(sale.PhoneId);
                    _inventorySubject.CheckStockLevel(phone.PhoneId, phone.StockQuantity);

                    // Create installment if needed
                    if (paymentStrategy is InstallmentPaymentStrategy installmentStrategy)
                    {
                        Installment installment = new Installment
                        {
                            SaleId = sale.SaleId,
                            TotalAmount = sale.TotalAmount,
                            MonthsDuration = installmentStrategy.GetMonths(),
                            MonthlyPayment = installmentStrategy.CalculateMonthlyPayment(baseAmount),
                            InterestRate = installmentStrategy.GetInterestRate(),
                            StartDate = DateTime.Now,
                            Status = "Active"
                        };
                        _installmentRepo.Add(installment);
                    }

                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Import Processing
        public bool ProcessImport(ImportRecord import)
        {
            try
            {
                import.ImportDate = DateTime.Now;
                import.TotalCost = import.UnitCost * import.Quantity;

                if (_importRepo.Add(import))
                {
                    // Update phone stock
                    _phoneRepo.UpdateStock(import.PhoneId, import.Quantity);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Get Sales Report
        public List<Sale> GetSalesReport(DateTime startDate, DateTime endDate)
        {
            return _saleRepo.GetSalesByDateRange(startDate, endDate);
        }

        // Get All Sales
        public List<Sale> GetAllSales()
        {
            return _saleRepo.GetAll();
        }

        // Get All Installments
        public List<Installment> GetAllInstallments()
        {
            return _installmentRepo.GetAll();
        }

        // Get All Imports
        public List<ImportRecord> GetAllImports()
        {
            return _importRepo.GetAll();
        }

        // Dashboard Statistics
        public decimal GetTotalRevenue()
        {
            List<Sale> sales = _saleRepo.GetAll();
            decimal total = 0;
            foreach (var sale in sales)
            {
                total += sale.TotalAmount;
            }
            return total;
        }

        public int GetTotalSalesCount()
        {
            return _saleRepo.GetAll().Count;
        }

        public int GetLowStockCount()
        {
            List<Phone> phones = _phoneRepo.GetAll();
            int count = 0;
            foreach (var phone in phones)
            {
                if (phone.StockQuantity <= 10)
                {
                    count++;
                }
            }
            return count;
        }
    }
}