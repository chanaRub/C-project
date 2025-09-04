using AutoMapper;
using Bl;
using Bl.BlApi;
using Bl.Blimplement;
using Dal;
using Dal.DalApi;
using FluentAssertions.Common;
using Microsoft.Extensions.DependencyInjection;


namespace Bl
{
    public class BlManager
    {
        public IBrideRepo brides { get; set; }
        public IPractyRepo practies { get; set; }
        public BlManager(string constStr)
        {
            ServiceCollection services = new ServiceCollection();
            services.AddAutoMapper(typeof(AutoMapper.AutoMapperProfile));
            services.AddSingleton<DalManager>(x => new DalManager(constStr));
           


            services.AddScoped<IBrideRepoBl, BrideRepoBl>();
            services.AddScoped<IPractyRepoBl, PractyRepoBl>();
            

            ServiceProvider servicesProvider = services.BuildServiceProvider();

            brides = servicesProvider.GetRequiredService<IBrideRepoBl>();
            practies= servicesProvider.GetRequiredService<IPractyRepoBl>();
        }
    }
}



   


  

