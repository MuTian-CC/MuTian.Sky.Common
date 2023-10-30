using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Common.Test
{
    public class User<T>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<User<T>> Users { get; set; }
        public List<T> Data { get; set; }
    }
}
