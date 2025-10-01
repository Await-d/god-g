using System;
using GodApi.Domain.Models.License;
using GodApi.Domain.Models.Access;

namespace GodApi.Application.License.DTOs;

public class SearchActivationCodesRequestDto
{
    public string? CodeValue { get; set; }
    public ActivationCodeType? CodeType { get; set; }
    public bool? IsActive { get; set; }
    public Guid? CreatedBy { get; set; }
    public string? BatchId { get; set; }
    public VipBenefitType? BenefitType { get; set; }
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
    public DateTime? ExpiresFrom { get; set; }
    public DateTime? ExpiresTo { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SortBy { get; set; }
    public bool IsDescending { get; set; } = false;
}