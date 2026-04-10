using LoLCoach.Summoner.Application.DTOs;
using AutoMapper;
using LoLCoach.Summoner.Domain.Entities;
using LoLCoach.Summoner.Domain.Aggregates;

namespace LoLCoach.Summoner.Application.Mappings
{
    public class SummonerMappingProfile : Profile
    {
        public SummonerMappingProfile()
        {
            CreateMap<SummonerProfile, SummonerProfileDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Summoner.Name))
                .ForMember(dest => dest.TagLine, opt => opt.MapFrom(src => src.Summoner.TagLine))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Summoner.SummonerLevel))
                .ForMember(dest => dest.ProfileIconId, opt => opt.MapFrom(src => src.Summoner.ProfileIconId))
                .ForMember(dest => dest.Region, opt => opt.MapFrom(src => src.Summoner.Region))
                .ForMember(dest => dest.Statistics, opt => opt.MapFrom(src => src.Statistics))
                .ForMember(dest => dest.RankedSoloStatistics, opt => opt.Ignore())
                .ForMember(dest => dest.RankedFlexStatistics, opt => opt.Ignore())
                .ForMember(dest => dest.RankedSoloEntry, opt => opt.Ignore())
                .ForMember(dest => dest.RankedFlexEntry, opt => opt.Ignore())
                .ForMember(dest => dest.RankedSoloHistory, opt => opt.Ignore())
                .ForMember(dest => dest.RankedFlexHistory, opt => opt.Ignore())
                .ForMember(dest => dest.RecentMatches, opt => opt.Ignore());

            CreateMap<Domain.ValueObjects.SummonerStats, StatisticsDto>()
                .ForMember(dest => dest.ChampionStats, opt => opt.MapFrom(src =>
                    src.ChampionStatistics.Values.OrderByDescending(c => c.Games).Take(10)));

            CreateMap<Domain.ValueObjects.ChampionStats, ChampionStatsDto>();

            CreateMap<Match, MatchSummaryDto>()
                .ForMember(dest => dest.Win, opt => opt.Ignore())
                .ForMember(dest => dest.ChampionId, opt => opt.Ignore())
                .ForMember(dest => dest.ChampionName, opt => opt.Ignore())
                .ForMember(dest => dest.Kills, opt => opt.Ignore())
                .ForMember(dest => dest.Deaths, opt => opt.Ignore())
                .ForMember(dest => dest.Assists, opt => opt.Ignore())
                .ForMember(dest => dest.KDA, opt => opt.Ignore());
        }
    }
}
