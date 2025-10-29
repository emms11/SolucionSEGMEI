using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SEGMEI.DAL.DBContext;
using Microsoft.EntityFrameworkCore;
//using SEGMEI.DAL.Interfaces;
//using SEGMEI.DAL.Implementacion;
//using SEGMEI.BLL.Interfaces;


namespace SEGMEI.IOC
{
    public static class Dependencia
    {
        public static void InyectarDependencia(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddDbContext<UdeMContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("CadenaSQL"));
            });
        }
    }
}
