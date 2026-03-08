using Manu_Track.Models;
using Manu_Track.Repositories;

namespace Manu_Track.Services
{
    public class MaterialsCostService
    {
        private readonly IMaterialShortageAlertRepository _alertRepository;
        private readonly IProductionCostTrackingRepository _costRepository;
        private readonly IBillOfMaterialRepository _bomRepository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IProductItemRepository _productItemRepository;

        public MaterialsCostService(
            IMaterialShortageAlertRepository alertRepository,
            IProductionCostTrackingRepository costRepository,
            IBillOfMaterialRepository bomRepository,
            IInventoryRepository inventoryRepository,
            IProductItemRepository productItemRepository)
        {
            _alertRepository = alertRepository;
            _costRepository = costRepository;
            _bomRepository = bomRepository;
            _inventoryRepository = inventoryRepository;
            _productItemRepository = productItemRepository;
        }

        public async Task<MaterialShortageAlert> CreateShortageAlertAsync(MaterialShortageAlert alert)
        {
            return await _alertRepository.AddAsync(alert);
        }

        public async Task<MaterialShortageAlert> CheckAndCreateShortageAlertAsync(
            int prodOrderId, int bomId, decimal requiredQty, decimal availableQty)
        {
            if (availableQty < requiredQty)
            {
                var bom = await _bomRepository.GetByIdAsync(bomId);
                var alert = new MaterialShortageAlert
                {
                    ProdOrder_Id = prodOrderId,
                    BOM_Id = bomId,
                    MaterialName = bom?.RawMaterial?.ProdName ?? "Unknown",
                    RequiredQuantity = requiredQty,
                    AvailableQuantity = availableQty,
                    ShortageQuantity = requiredQty - availableQty,
                    AlertStatus = "Active",
                    IsUrgent = (requiredQty - availableQty) > (requiredQty * 0.5m),
                    AlertDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                return await CreateShortageAlertAsync(alert);
            }
            return null;
        }

        public async Task<IEnumerable<MaterialShortageAlert>> GetActiveAlertsAsync()
        {
            return await _alertRepository.GetActiveAlertsAsync();
        }

        public async Task<IEnumerable<MaterialShortageAlert>> GetUrgentAlertsAsync()
        {
            return await _alertRepository.GetUrgentAlertsAsync();
        }

        public async Task<MaterialShortageAlert> ResolveAlertAsync(int alertId, string resolutionNotes)
        {
            var alert = await _alertRepository.GetByIdAsync(alertId);
            if (alert != null)
            {
                alert.AlertStatus = "Resolved";
                alert.ResolutionNotes = resolutionNotes;
                alert.ResolvedDate = DateTime.UtcNow;
                alert.UpdatedAt = DateTime.UtcNow;
                alert = await _alertRepository.UpdateAsync(alert);
            }
            return alert;
        }

        public async Task<int> GetActiveAlertCountAsync()
        {
            return await _alertRepository.GetActiveAlertCountAsync();
        }

        public async Task<ProductionCostTracking> CreateCostTrackingAsync(ProductionCostTracking costTracking)
        {
            costTracking.TotalActualCost = costTracking.MaterialCost + costTracking.LaborCost + costTracking.OverheadCost;
            
            if (costTracking.BudgetedCost > 0)
            {
                costTracking.CostVariancePercentage = (decimal)((costTracking.TotalActualCost - costTracking.BudgetedCost) * 100 / costTracking.BudgetedCost);
            }

            return await _costRepository.AddAsync(costTracking);
        }

        public async Task<ProductionCostTracking> UpdateCostTrackingAsync(ProductionCostTracking costTracking)
        {
            costTracking.TotalActualCost = costTracking.MaterialCost + costTracking.LaborCost + costTracking.OverheadCost;
            
            if (costTracking.BudgetedCost > 0)
            {
                costTracking.CostVariancePercentage = (decimal)((costTracking.TotalActualCost - costTracking.BudgetedCost) * 100 / costTracking.BudgetedCost);
            }

            costTracking.UpdatedAt = DateTime.UtcNow;
            return await _costRepository.UpdateAsync(costTracking);
        }

        public async Task<ProductionCostTracking> GetCostByProductOrderAsync(int prodOrderId)
        {
            return await _costRepository.GetByProductOrderAsync(prodOrderId);
        }

        public async Task<IEnumerable<ProductionCostTracking>> GetOverBudgetOrdersAsync()
        {
            return await _costRepository.GetOverBudgetAsync();
        }

        public async Task<decimal> GetTotalActualCostAsync(int prodOrderId)
        {
            return await _costRepository.GetTotalActualCostAsync(prodOrderId);
        }

        public async Task<decimal> GetTotalBudgetedCostAsync(int prodOrderId)
        {
            return await _costRepository.GetTotalBudgetedCostAsync(prodOrderId);
        }

        public async Task<decimal> CalculateLaborCostAsync(int prodOrderId, int laborHours, decimal hourlyRate)
        {
            return laborHours * hourlyRate;
        }

        public async Task<decimal> CalculateProfitabilityAsync(int prodOrderId, decimal revenue)
        {
            var totalCost = await GetTotalActualCostAsync(prodOrderId);
            return revenue - totalCost;
        }

        public async Task<decimal> GetProfitMarginPercentageAsync(int prodOrderId, decimal revenue)
        {
            if (revenue == 0) return 0;
            var profit = await CalculateProfitabilityAsync(prodOrderId, revenue);
            return (profit / revenue) * 100;
        }
    }
}
