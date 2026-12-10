using PowerFitness.BLL.Services.Interfaces;
using PowerFitness.BLL.ViewModels.PlanViewModels;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;

namespace PowerFitness.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PlanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _unitOfWork.GetRepository<PlanEntity>().GetAllAsync(ct: ct);
            return plans.Select(MapToViewModel);
        }

        public async Task<PlanViewModel?> GetPlanByIdAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<PlanEntity>().GetByIdAsync(planId, ct);
            return plan is null ? null : MapToViewModel(plan);
        }

        private static PlanViewModel MapToViewModel(PlanEntity plan) => new()
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price,
            IsActive = plan.IsActive
        };
    }
}
