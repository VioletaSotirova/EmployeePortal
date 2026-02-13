namespace EmployeePortal.Services.Data.Interfaces
{
    public interface ILeaveSummaryService
    {
        Task EnsureYearlySummariesAsync(string userId);
    }
}
