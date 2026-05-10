using AutoMapper;
using OrcaFlow.Application.DTOs;
using OrcaFlow.Domain.Entities;
using OrcaFlow.Domain.Enums;

namespace OrcaFlow.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Client, ClientDto>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Value))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.Phone != null ? s.Phone.Value : null))
            .ForMember(d => d.Document, o => o.MapFrom(s => s.Document != null ? s.Document.Value : null))
            .ForMember(d => d.QuoteCount, o => o.MapFrom(s => s.Quotes.Count(q => !q.IsDeleted)));

        CreateMap<Client, ClientSummaryDto>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Value));

        CreateMap<Product, ProductDto>();

        CreateMap<QuoteItem, QuoteItemDto>();

        CreateMap<QuoteActivity, QuoteActivityDto>();

        CreateMap<Quote, QuoteDto>()
            .ForMember(d => d.ClientName, o => o.MapFrom(s => s.Client.Name))
            .ForMember(d => d.ClientCompany, o => o.MapFrom(s => s.Client.CompanyName))
            .ForMember(d => d.ClientEmail, o => o.MapFrom(s => s.Client.Email.Value))
            .ForMember(d => d.StatusLabel, o => o.MapFrom(s => GetStatusLabel(s.Status)))
            .ForMember(d => d.IsExpired, o => o.MapFrom(s =>
                s.ValidUntil < DateTime.UtcNow.Date && s.Status != QuoteStatus.Won && s.Status != QuoteStatus.Lost))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Items))
            .ForMember(d => d.Activities, o => o.MapFrom(s => s.Activities.OrderByDescending(a => a.OccurredAt)));

        CreateMap<Quote, QuoteSummaryDto>()
            .ForMember(d => d.ClientName, o => o.MapFrom(s => s.Client.Name))
            .ForMember(d => d.ClientCompany, o => o.MapFrom(s => s.Client.CompanyName))
            .ForMember(d => d.StatusLabel, o => o.MapFrom(s => GetStatusLabel(s.Status)))
            .ForMember(d => d.IsExpired, o => o.MapFrom(s =>
                s.ValidUntil < DateTime.UtcNow.Date && s.Status != QuoteStatus.Won && s.Status != QuoteStatus.Lost));
    }

    private static string GetStatusLabel(QuoteStatus status) => status switch
    {
        QuoteStatus.Draft => "Rascunho",
        QuoteStatus.Sent => "Enviado",
        QuoteStatus.Viewed => "Visualizado",
        QuoteStatus.Won => "Ganho",
        QuoteStatus.Lost => "Perdido",
        QuoteStatus.Expired => "Expirado",
        _ => status.ToString()
    };
}
