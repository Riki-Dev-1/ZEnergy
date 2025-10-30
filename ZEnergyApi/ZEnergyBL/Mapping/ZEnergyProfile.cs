using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZEnergyDAL.EF.Models;
using ZEnergyEntities;

namespace ZEnergyBL.Mapping
{
    public class ZEnergyProfile: Profile
    {
        public ZEnergyProfile()
        {
            CreateMap<Car, CarDTO>().ReverseMap();

            CreateMap<Station, StationDTO>().ReverseMap();
        }
    }
}
