using AutoMapper;
using IQSMART.Shared.Data.SalesAndLabour.SalesDcndInvoice;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufscturingDcInvVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MfgDcInvProfile
{
    public class MfgDcInvProfile : Profile
    {
        public MfgDcInvProfile()
        {
            // Entity -> VM
            CreateMap<MfgDcInv, MfgDcInvVM>()
                .ForMember(dest => dest.CustName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustName : string.Empty))
                .ForMember(dest => dest.MfgDcSubVM, opt => opt.MapFrom(src => src.MfgDcSub));

            // VM -> Entity
            CreateMap<MfgDcInvVM, MfgDcInv>()
                .ForMember(dest => dest.Customer, opt => opt.Ignore())
                .ForMember(dest => dest.Consignee, opt => opt.Ignore())
                .ForMember(dest => dest.MfgDcSub, opt => opt.Ignore());
        }
    }
}
