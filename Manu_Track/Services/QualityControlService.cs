using Manu_Track.Models;
using Manu_Track.Repositories;

namespace Manu_Track.Services
{
    public class QualityControlService
    {
        private readonly IQualityControlRepository _qualityControlRepository;
        private readonly IProductDefectRepository _defectRepository;
        private readonly IQCInspectionPointRepository _inspectionPointRepository;
        private readonly IProductionStatusRepository _productionStatusRepository;
        private readonly AuditLogService _auditLogService;

        public QualityControlService(
            IQualityControlRepository qualityControlRepository,
            IProductDefectRepository defectRepository,
            IQCInspectionPointRepository inspectionPointRepository,
            IProductionStatusRepository productionStatusRepository,
            AuditLogService auditLogService)
        {
            _qualityControlRepository = qualityControlRepository;
            _defectRepository = defectRepository;
            _inspectionPointRepository = inspectionPointRepository;
            _productionStatusRepository = productionStatusRepository;
            _auditLogService = auditLogService;
        }

        public async Task<QualityControl> CreateQualityControlAsync(QualityControl qualityControl)
        {
            return await _qualityControlRepository.AddAsync(qualityControl);
        }

        public async Task<QualityControl> UpdateQualityControlAsync(QualityControl qualityControl)
        {
            qualityControl.UpdatedAt = DateTime.UtcNow;
            return await _qualityControlRepository.UpdateAsync(qualityControl);
        }

        public async Task<IEnumerable<QualityControl>> GetQCByProductOrderAsync(int prodOrderId)
        {
            return await _qualityControlRepository.GetByProductOrderAsync(prodOrderId);
        }

        public async Task<IEnumerable<QualityControl>> GetFailedQCRecordsAsync()
        {
            return await _qualityControlRepository.GetFailedQCAsync();
        }

        public async Task<decimal> GetAverageDefectPercentageAsync(int prodOrderId)
        {
            return await _qualityControlRepository.GetAverageDefectPercentageAsync(prodOrderId);
        }

        public async Task<ProductDefect> LogProductDefectAsync(ProductDefect defect)
        {
            return await _defectRepository.AddAsync(defect);
        }

        public async Task<IEnumerable<ProductDefect>> GetDefectsByCategoryAsync(string category)
        {
            return await _defectRepository.GetByCategoryAsync(category);
        }

        public async Task<int> GetOpenDefectsCountAsync()
        {
            return await _defectRepository.GetOpenDefectsCountAsync();
        }

        public async Task<ProductDefect> ResolveDefectAsync(int defectId, string resolutionNotes)
        {
            var defect = await _defectRepository.GetByIdAsync(defectId);
            if (defect != null)
            {
                defect.DefectStatus = "Resolved";
                defect.ResolutionNotes = resolutionNotes;
                defect.ResolvedDate = DateTime.UtcNow;
                defect.UpdatedAt = DateTime.UtcNow;
                defect = await _defectRepository.UpdateAsync(defect);
            }
            return defect;
        }

        public async Task<IEnumerable<QCInspectionPoint>> GetInspectionPointsByStageAsync(string stage)
        {
            return await _inspectionPointRepository.GetByStageAsync(stage);
        }

        public async Task<IEnumerable<QCInspectionPoint>> GetAllActiveInspectionPointsAsync()
        {
            return await _inspectionPointRepository.GetActiveAsync();
        }

        public async Task<QCInspectionPoint> CreateInspectionPointAsync(QCInspectionPoint inspectionPoint)
        {
            return await _inspectionPointRepository.AddAsync(inspectionPoint);
        }
    }
}
