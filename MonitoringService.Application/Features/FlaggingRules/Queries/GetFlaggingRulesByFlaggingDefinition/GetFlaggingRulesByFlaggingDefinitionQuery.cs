using MediatR;
using MonitoringService.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonitoringService.Application.Features.FlaggingRules.Queries.GetFlaggingRulesByFlaggingDefinition
{
    public record GetFlaggingRulesByFlaggingDefinitionQuery(int FlaggingDefinitionId) : IRequest<IEnumerable<FlaggingRuleDto>>;
}
