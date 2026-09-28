using OpenSale.Components.Pages.CEST.Data;
using OpenSale.Components.Pages.NCM.Data;
using OpenSale.DTO;

namespace  OpenSale.Model;

public class ProductBatchFilter()
{
    public TaxClassificationDTO? TaxClassificationDTO { get; set; }
    public NcmDTO? NcmDTO { get; set; }
    public CestDto? CESTDTO { get; set; }
    public SectionDTO? SectionDTO { get; set; }
    public GroupDTO? GroupDTO { get; set; }
    public SubgroupDTO? SubgroupDTO { get; set; }
    public SimilarDTO? SimilarDTO { get; set; }
}