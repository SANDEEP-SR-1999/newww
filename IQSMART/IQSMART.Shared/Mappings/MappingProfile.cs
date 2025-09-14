using AutoMapper;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ===================== Entity -> VM =====================
            CreateMap<MfgQuote, MfgQuoteVM>()
                .ForMember(dest => dest.CustName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustName : string.Empty))
                .ForMember(dest => dest.CustAddress, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustAddr : string.Empty))
                .ForMember(dest => dest.ContactNo, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.ContactNo : string.Empty))
                .ForMember(dest => dest.GSTNo, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.GSTNo : string.Empty))
                .ForMember(dest => dest.PANNo, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.PANNo : string.Empty))

                // Shipping / Consignee
                .ForMember(dest => dest.ShippingName, opt => opt.MapFrom(src => src.Consinee != null ? src.Consinee.AltCustName : string.Empty))
                .ForMember(dest => dest.ShippingAddress, opt => opt.MapFrom(src => src.Consinee != null ? src.Consinee.AltCustAddr1 + src.Consinee.AltCustAddr2 : string.Empty))
                .ForMember(dest => dest.ShippingGstin, opt => opt.MapFrom(src => src.Consinee != null ? src.Consinee.GSTNo : string.Empty))
                .ForMember(dest => dest.ShippingContactNo, opt => opt.MapFrom(src => src.Consinee != null ? src.Consinee.ContactNo : string.Empty))

                // Contact Person
                .ForMember(dest => dest.ContactPerson, opt => opt.MapFrom(src => src.ContactPerson != null ? src.ContactPerson.ContactPersonName : string.Empty))

                // Currency
                .ForMember(dest => dest.CurrName, opt => opt.MapFrom(src => src.Currency != null ? src.Currency.CurrName : string.Empty))
                .ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.Currency != null ? src.Currency.Symbol : string.Empty))

                // Terms & Conditions
                .ForMember(dest => dest.Details, opt => opt.MapFrom(src => src.TermsAndConditions != null ? src.TermsAndConditions.Details : string.Empty))

                // Child Collection
                .ForMember(dest => dest.MfgQuoteSubVM, opt => opt.MapFrom(src => src.MfgQuoteSub));

            CreateMap<MfgQuoteSub, MfgQuoteSubVM>()
                .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : string.Empty))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemName : string.Empty))
                .ForMember(dest => dest.HsnCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.HSNCode : string.Empty))
                .ForMember(dest => dest.MeasureUnit, opt => opt.MapFrom(src => src.Item != null ? src.Item.MeasureUnit : string.Empty))
                .ForMember(dest => dest.CostCenterName, opt => opt.MapFrom(src => src.CostCenter != null ? src.CostCenter.CostCenterName : string.Empty));

            // ===================== VM -> Entity =====================
            CreateMap<MfgQuoteVM, MfgQuote>()
                .ForMember(dest => dest.Customer, opt => opt.Ignore()) // handled separately
                .ForMember(dest => dest.Currency, opt => opt.Ignore())
                .ForMember(dest => dest.Consinee, opt => opt.Ignore())
                .ForMember(dest => dest.ContactPerson, opt => opt.Ignore())
                .ForMember(dest => dest.TermsAndConditions, opt => opt.Ignore())
                .ForMember(dest => dest.MfgQuoteSub, opt => opt.MapFrom(src => src.MfgQuoteSubVM));

            CreateMap<MfgQuoteSubVM, MfgQuoteSub>()
                .ForMember(dest => dest.Item, opt => opt.Ignore())
                .ForMember(dest => dest.CostCenter, opt => opt.Ignore())
                .ForMember(dest => dest.EnquirySalesSub, opt => opt.Ignore());
        }
    }

}
