using System;
using System.Collections.Generic;
using GodApi.Domain.Models.License;
using GodApi.Domain.Models.Access;

namespace GodApi.Application.License.DTOs;

public class ActivationCodeUsageResultDto
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public string? CodeValue { get; set; }
    public ActivationCodeType? CodeType { get; set; }
    public VipBenefitType? BenefitType { get; set; }
    public int? BenefitValue { get; set; }
    public Guid UserId { get; set; }
    public DateTime UsedAt { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public Dictionary<string, object>? AdditionalData { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
}