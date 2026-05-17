namespace NevanaGear.Application.DTOs.Dashboard;

public sealed record DashboardStatsResponse(
    int TotalTools,
    int AvailableTools,
    int BorrowedTools,
    int LostTools,
    decimal LossRate);
