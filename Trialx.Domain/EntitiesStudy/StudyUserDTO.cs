using Trialx.Domain.Enum;

namespace Trialx.Domain.EntitiesStudy;

public class StudyUserDTO
{
    public Guid StudyId { get; set; }
    public List<GuidItemModel>? SelectedUser { get; set; } = new List<GuidItemModel>();

    public List<GuidItemModel>? NotSelectedUser { get; set; } = new List<GuidItemModel>();
}