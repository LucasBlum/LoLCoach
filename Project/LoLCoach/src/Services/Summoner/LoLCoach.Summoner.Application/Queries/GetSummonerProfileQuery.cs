using LoLCoach.Summoner.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using LoLCoach.SharedKernel.Results;

namespace LoLCoach.Summoner.Application.Queries
{
    public record GetSummonerProfileQuery : IRequest<Result<SummonerProfileDto>>
    {
        public string Puuid { get; init; } = string.Empty;
        public int MatchCount { get; init; } = 20;
    }
}
