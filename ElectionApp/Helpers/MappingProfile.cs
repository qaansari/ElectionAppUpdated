using ElectionApp.Models;
using ElectionApp.ViewModels;
using Mapster;

namespace ElectionApp.Helpers
{
    public class MappingProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.Default.PreserveReference(true);
            config.NewConfig<RoleVM, Role>().TwoWays();
            config.NewConfig<UserVM, User>().TwoWays();
            config.NewConfig<PartyVM, Party>().TwoWays();
            config.NewConfig<AssemblyTypeVM, AssemblyType>().TwoWays();
            config.NewConfig<CandidateSymbolVM, CandidateSymbol>().TwoWays();
            config.NewConfig<CandidateVM, Candidate>().TwoWays();
            config.NewConfig<ConstituencyVM, Constituency>().TwoWays();
            config.NewConfig<ElectionTemplateVM, ElectionTemplate>().TwoWays();
            config.NewConfig<CandidateConstituencyVM, CandidateConstituency>().TwoWays();
            config.NewConfig<ResultTemplateVM, ResultTemplate>().TwoWays();
            config.NewConfig<ResultTemplateHistoryVM, ResultTemplateHistory>().TwoWays();
            //Additional Mappings For User Dashboard UI
            config.NewConfig<DashboardConstituencyVM, CandidateConstituency>().TwoWays();
        }
    }
}
