using System;
using System.Collections.Generic;
using GodApi.Domain.Models.License;
using GodApi.Domain.Models.Access;

namespace GodApi.Application.License.DTOs;

public class ActivationCodeValidationDto
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
    public string? CodeValue { get; set; }
    public ActivationCodeType? CodeType { get; set; }
    public VipBenefitType? BenefitType { get; set; }
    public int? BenefitValue { get; set; }
    public DateTime? ValidUntil { get; set; }
    public int UsedCount { get; set; }
    public int? MaxUsageCount { get; set; }
    public bool IsActive { get; set; }
    public bool IsExpired { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
}