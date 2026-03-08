using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class BillOfMaterialRepository : Repository<BillOfMaterial>, IBillOfMaterialRepository
    {
        private readonly ApplicationDBContext _context;

        public BillOfMaterialRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<BillOfMaterial>> GetByProductItemAsync(int productItemId)
        {
            return await _context.BillOfMaterials
                .Where(bom => bom.ProductItem_Id == productItemId)
                .Include(bom => bom.ProductItem)
                .Include(bom => bom.RawMaterial)
                .OrderByDescending(bom => bom.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<BillOfMaterial>> GetActiveByProductItemAsync(int productItemId)
        {
            return await _context.BillOfMaterials
                .Where(bom => bom.ProductItem_Id == productItemId && bom.IsActive && bom.Status == "Active")
                .Include(bom => bom.ProductItem)
                .Include(bom => bom.RawMaterial)
                .OrderBy(bom => bom.RawMaterial.ProdName)
                .ToListAsync();
        }

        public async Task<List<BillOfMaterial>> GetByVersionAsync(int productItemId, string version)
        {
            return await _context.BillOfMaterials
                .Where(bom => bom.ProductItem_Id == productItemId && bom.Version == version)
                .Include(bom => bom.ProductItem)
                .Include(bom => bom.RawMaterial)
                .ToListAsync();
        }

        public async Task<BillOfMaterial> GetActiveVersionAsync(int productItemId, int rawMaterialId)
        {
            return await _context.BillOfMaterials
                .Where(bom => bom.ProductItem_Id == productItemId && 
                             bom.RawMaterial_Id == rawMaterialId && 
                             bom.IsActive && 
                             bom.Status == "Active")
                .Include(bom => bom.ProductItem)
                .Include(bom => bom.RawMaterial)
                .OrderByDescending(bom => bom.EffectiveDate)
                .FirstOrDefaultAsync();
        }

        public async Task<List<BillOfMaterial>> GetAllWithDetailsAsync()
        {
            return await _context.BillOfMaterials
                .Include(bom => bom.ProductItem)
                .Include(bom => bom.RawMaterial)
                .OrderByDescending(bom => bom.CreatedAt)
                .ToListAsync();
        }

        public async Task<BillOfMaterial> GetWithDetailsAsync(int id)
        {
            return await _context.BillOfMaterials
                .Include(bom => bom.ProductItem)
                .Include(bom => bom.RawMaterial)
                .FirstOrDefaultAsync(bom => bom.BOM_Id == id);
        }

        public async Task<bool> DeleteByProductItemAsync(int productItemId)
        {
            var boms = await _context.BillOfMaterials
                .Where(bom => bom.ProductItem_Id == productItemId)
                .ToListAsync();

            _context.BillOfMaterials.RemoveRange(boms);
            return true;
        }

        public async Task<bool> DeactivateVersionAsync(int productItemId, string version)
        {
            var boms = await _context.BillOfMaterials
                .Where(bom => bom.ProductItem_Id == productItemId && bom.Version == version)
                .ToListAsync();

            foreach (var bom in boms)
            {
                bom.IsActive = false;
                bom.Status = "Inactive";
                bom.ExpiryDate = DateTime.UtcNow;
                bom.UpdatedAt = DateTime.UtcNow;
            }

            return true;
        }

        public async Task<bool> ActivateVersionAsync(int bomId)
        {
            var bom = await _context.BillOfMaterials.FindAsync(bomId);
            if (bom == null) return false;

            // Deactivate other active BOMs for the same product and raw material
            var otherBoms = await _context.BillOfMaterials
                .Where(b => b.ProductItem_Id == bom.ProductItem_Id && 
                           b.RawMaterial_Id == bom.RawMaterial_Id && 
                           b.BOM_Id != bomId && 
                           b.IsActive)
                .ToListAsync();

            foreach (var other in otherBoms)
            {
                other.IsActive = false;
                other.Status = "Inactive";
                other.ExpiryDate = DateTime.UtcNow;
            }

            bom.IsActive = true;
            bom.Status = "Active";
            bom.EffectiveDate = DateTime.UtcNow;
            bom.UpdatedAt = DateTime.UtcNow;

            return true;
        }
    }
}
