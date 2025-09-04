using Dal.DalApi;
using Dal.Dalimplemation;
using Dal.Do;
using FluentAssertions.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class DalManager
    {
        public IBrideRepo brides { get; set; }
        public IMeetingRepo meeting { get; set; }
        public IPractyRepo practy { get; set; }
        public IBrideRepo BrideRepo { get; set; }
        public IPractyRepo PractyRepo { get; set; }


        public DalManager(string connStr)
        {
            ServiceCollection collections = new ServiceCollection();

            collections.AddSingleton<serverContext>();
           // collections.AddDbContext<serverContext>();
            collections.AddScoped<IBrideRepo, BrideRepo>();
            collections.AddScoped<IMeetingRepo, MeetingRepo>();
            collections.AddScoped<IPractyRepo, PractyRepo>();


            collections.AddDbContext<serverContext>(opt => opt.UseSqlServer(connStr));

            ServiceProvider provider = collections.BuildServiceProvider();

            brides = provider.GetRequiredService<IBrideRepo>();
            meeting=provider.GetRequiredService<IMeetingRepo>();
            practy=provider.GetRequiredService<IPractyRepo>();
        }
    }

}
