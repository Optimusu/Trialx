using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Trialx.Domain.Entities;
using Trialx.Domain.Enum;
using Trialx.Domain.Resources;

namespace Trialx.Domain.EntitiesStudy;

public class EdocStudy
{
    [Key]
    public Guid EdocStudyId { get; set; }

    [Display(Name = "SubCategory")]
    public Guid EdocSubCategoryId { get; set; }

    [Display(Name = "Study")]
    public Guid StudyId { get; set; }

    //Fecha de Creado el Archivo y Cual Usuario lo hizo
    [Display(Name = nameof(Resource.Date_Created), ResourceType = typeof(Resource))]
    public DateTime? DateCreated { get; set; }

    [Display(Name = "ShowExpirationDate")]
    public bool ShowExpiration { get; set; }

    //Fecha de Creado el Archivo y Cual Usuario lo hizo
    [Display(Name = "Expiration")]
    public DateTime? DateExpiration { get; set; }

    public Guid UserId { get; set; }

    [Display(Name = "Version")]
    public string? Version { get; set; }

    [MaxLength(50, ErrorMessageResourceName = nameof(Resource.Validation_MaxLength), ErrorMessageResourceType = typeof(Resource))]
    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = nameof(Resource.Title), ResourceType = typeof(Resource))]
    public string Title { get; set; } = null!;

    [MaxLength(256, ErrorMessageResourceName = nameof(Resource.Validation_MaxLength), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = nameof(Resource.Comments), ResourceType = typeof(Resource))]
    public string? Comments { get; set; }

    [MaxLength(50, ErrorMessageResourceName = nameof(Resource.Validation_MaxLength), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = nameof(Resource.Photo), ResourceType = typeof(Resource))]
    public string? FileNameOriginal { get; set; }

    [Display(Name = nameof(Resource.Photo), ResourceType = typeof(Resource))]
    public string? File { get; set; }

    [Display(Name = "Sign")]
    public bool Signing { get; set; }

    [Display(Name = "Status")]
    public EdocStatus? EdocStatus { get; set; }

    //Este nos indicar que ya tiene por lo menos una firma y no se puede sustituir, cambiar o eliminar por nadie
    [Display(Name = "Firmado Ya")]
    public bool AlreadySing { get; set; }

    //TODO: Cambio de ruta para Imagenes

    [NotMapped]
    public string? ImgBase64 { get; set; }

    [NotMapped]
    public string? FileFullPath { get; set; }

    [NotMapped]
    public string? FileMimeType { get; set; }

    [NotMapped]
    public long? FileSizeInBytes { get; set; }

    [NotMapped]
    [Display(Name = "Who Create Doc")]
    public string? NameWhoCreatedEdoc { get; set; }

    [NotMapped]
    public List<GuidItemModel>? SelectedUser { get; set; } = new List<GuidItemModel>();

    [NotMapped]
    public List<GuidItemModel>? NotSelectedUser { get; set; } = new List<GuidItemModel>();

    //Relaciones

    public int CorporationId { get; set; }
    public Corporation? Corporation { get; set; }

    public EdocSubCategory? EdocSubCategory { get; set; }

    public Study? Study { get; set; }

    public ICollection<EdocSigner>? EdocSigners { get; set; }
}