using Manu_Track.Models;
using Manu_Track.Repositories;

namespace Manu_Track.Services
{
    public class ProductionWorkflowService
    {
        private readonly IProductionStageTransitionRepository _transitionRepository;
        private readonly IProductionTimeTrackingRepository _timeTrackingRepository;
        private readonly IWorkInProgressRepository _wipRepository;
        private readonly IProductOrderRepository _productOrderRepository;
        private readonly AuditLogService _auditLogService;

        public ProductionWorkflowService(
            IProductionStageTransitionRepository transitionRepository,
            IProductionTimeTrackingRepository timeTrackingRepository,
            IWorkInProgressRepository wipRepository,
            IProductOrderRepository productOrderRepository,
            AuditLogService auditLogService)
        {
            _transitionRepository = transitionRepository;
            _timeTrackingRepository = timeTrackingRepository;
            _wipRepository = wipRepository;
            _productOrderRepository = productOrderRepository;
            _auditLogService = auditLogService;
        }

        public async Task<ProductionStageTransition> TransitionToNextStageAsync(
            int prodOrderId, string toStage, string notes, string transitionedBy)
        {
            var productOrder = await _productOrderRepository.GetByIdAsync(prodOrderId);
            if (productOrder == null)
                throw new Exception("Product order not found");

            var transition = new ProductionStageTransition
            {
                ProdOrder_Id = prodOrderId,
                FromStage = productOrder.CurrentStatus,
                ToStage = toStage,
                TransitionDate = DateTime.UtcNow,
                Notes = notes,
                TransitionedBy = transitionedBy,
                CreatedAt = DateTime.UtcNow
            };

            await _transitionRepository.AddAsync(transition);
            
            // Update product order status
            productOrder.CurrentStatus = toStage;
            await _productOrderRepository.UpdateAsync(productOrder);

            await _transitionRepository.SaveChangesAsync();

            return transition;
        }

        public async Task<IEnumerable<ProductionStageTransition>> GetStageHistoryAsync(int prodOrderId)
        {
            return await _transitionRepository.GetByProductOrderAsync(prodOrderId);
        }

        public async Task<ProductionTimeTracking> TrackStageTimeAsync(ProductionTimeTracking timeTracking)
        {
            return await _timeTrackingRepository.AddAsync(timeTracking);
        }

        public async Task<ProductionTimeTracking> UpdateActualTimeAsync(
            int timeTrackingId, DateTime actualStart, DateTime actualEnd, string delayReason)
        {
            var timeTracking = await _timeTrackingRepository.GetByIdAsync(timeTrackingId);
            if (timeTracking == null)
                throw new Exception("Time tracking record not found");

            timeTracking.ActualStartDate = actualStart;
            timeTracking.ActualEndDate = actualEnd;
            timeTracking.ActualHours = (int)(actualEnd - actualStart).TotalHours;
            
            // Calculate variance
            timeTracking.VariancePercentage = (int)((timeTracking.ActualHours - timeTracking.EstimatedHours) * 100 / timeTracking.EstimatedHours);
            timeTracking.DelayReason = delayReason;
            timeTracking.UpdatedAt = DateTime.UtcNow;

            return await _timeTrackingRepository.UpdateAsync(timeTracking);
        }

        public async Task<IEnumerable<ProductionTimeTracking>> GetDelayedStagesAsync()
        {
            return await _timeTrackingRepository.GetDelayedStagesAsync();
        }

        public async Task<WorkInProgress> CreateWIPRecordAsync(WorkInProgress wip)
        {
            return await _wipRepository.AddAsync(wip);
        }

        public async Task<WorkInProgress> UpdateWIPProgressAsync(int wipId, int completionPercentage)
        {
            var wip = await _wipRepository.GetByIdAsync(wipId);
            if (wip == null)
                throw new Exception("WIP record not found");

            wip.CompletionPercentage = completionPercentage;
            wip.UpdatedAt = DateTime.UtcNow;

            if (completionPercentage == 100)
            {
                wip.CompletedDate = DateTime.UtcNow;
            }

            return await _wipRepository.UpdateAsync(wip);
        }

        public async Task<WorkInProgress> GetWIPByProductOrderAsync(int prodOrderId)
        {
            return await _wipRepository.GetByProductOrderAsync(prodOrderId);
        }

        public async Task<IEnumerable<WorkInProgress>> GetInProgressOrdersAsync()
        {
            return await _wipRepository.GetInProgressAsync();
        }

        public async Task<int> GetTotalWIPQuantityAsync()
        {
            return await _wipRepository.GetTotalWIPQuantityAsync();
        }

        public async Task<double> GetAverageProductionTimeAsync(int prodOrderId)
        {
            var records = await _timeTrackingRepository.GetByProductOrderAsync(prodOrderId);
            if (!records.Any()) return 0;
            return records.Average(r => r.ActualHours);
        }
    }
}
