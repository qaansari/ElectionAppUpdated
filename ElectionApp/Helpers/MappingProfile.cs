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
            config.NewConfig<CountryVM, Country>().TwoWays();
            config.NewConfig<ElectionVM, Election>().TwoWays();
            config.NewConfig<ProvinceState, ProvinceStateVM>()
                .Map(dest => dest.CountryName, src => src.Country != null ? src.Country.Name : null);
            config.NewConfig<ProvinceStateVM, ProvinceState>();

            config.NewConfig<City, CityVM>()
                .Map(dest => dest.CountryName, src => src.Country != null ? src.Country.Name : null)
                .Map(dest => dest.ProvinceStateName, src => src.ProvinceState != null ? src.ProvinceState.Name : null);
            config.NewConfig<CityVM, City>();

            config.NewConfig<Constituency, ConstituencyVM>()
                .Map(dest => dest.CityName, src => src.City != null ? src.City.Name : null)
                .Map(dest => dest.ProvinceStateID, src => src.City != null ? src.City.ProvinceStateID : null)
                .Map(dest => dest.ProvinceStateName, src => src.City != null && src.City.ProvinceState != null ? src.City.ProvinceState.Name : null)
                .Map(dest => dest.CountryID, src => src.City != null ? src.City.CountryID : (int?)null)
                .Map(dest => dest.CountryName, src => src.City != null && src.City.Country != null ? src.City.Country.Name : null);
            config.NewConfig<ConstituencyVM, Constituency>();
        }
    }
}
