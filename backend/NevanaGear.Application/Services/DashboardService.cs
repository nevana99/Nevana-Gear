using NevanaGear.Application.DTOs.Dashboard;
using NevanaGear.Application.Interfaces;

namespace NevanaGear.Application.Services;

public sealed class DashboardService(IToolRepository tools)
{
    public Task<DashboardStatsResponse> GetStatsAsync(CancellationToken cancellationToken)
    {
        return tools.GetDashboardStatsAsync(cancellationToken);
    }
}
