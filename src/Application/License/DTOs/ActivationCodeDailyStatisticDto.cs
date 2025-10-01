using System;

namespace GodApi.Application.License.DTOs;

public class ActivationCodeDailyStatisticDto
{
    public DateTime Date { get; set; }
    public int GeneratedCount { get; set; }
    public int UsedCount { get; set; }
    public int ActiveCount { get; set; }
    public int ExpiredCount { get; set; }
}