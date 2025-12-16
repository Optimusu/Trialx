using Trialx.Domain.EntitiesGen;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.Services.InterfacesGen;

public interface IDocumentTypeService
{
    Task<ActionResponse<IEnumerable<DocumentType>>> ComboAsync();

    Task<ActionResponse<IEnumerable<DocumentType>>> GetAsync(PaginationDTO pagination);

    Task<ActionResponse<DocumentType>> GetAsync(int id);

    Task<ActionResponse<DocumentType>> UpdateAsync(DocumentType modelo);

    Task<ActionResponse<DocumentType>> AddAsync(DocumentType modelo);

    Task<ActionResponse<bool>> DeleteAsync(int id);
}