namespace MDMS.Application.DTOs.AuditLogs;

public class AuditSummaryDto
{
    public int TotalLogs { get; set; }

    public int SuccessfulActions { get; set; }

    public int FailedActions { get; set; }

    public int OtherActions { get; set; }

    public int TodayLogs { get; set; }

    public int LastSevenDaysLogs { get; set; }

    public int UniqueUsers { get; set; }

    public decimal SuccessRate { get; set; }
}