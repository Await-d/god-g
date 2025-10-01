using System;
using GodApi.Domain.Models.License;
using GodApi.Domain.Models.Access;

namespace GodApi.Application.License.DTOs;

public class ExportActivationCodesRequestDto
{
    public ExportFormat Format { get; set; } = ExportFormat.Csv;
    public ActivationCodeType? CodeType { get; set; }
    public bool? IsActive { get; set; }
    public Guid? CreatedBy { get; set; }
    public VipBenefitType? BenefitType { get; set; }
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
    public DateTime? ExpiresFrom { get; set; }
    public DateTime? ExpiresTo { get; set; }
    public bool IncludeActivationRecords { get; set; } = false;
}