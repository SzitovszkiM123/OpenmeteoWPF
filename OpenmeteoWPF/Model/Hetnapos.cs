using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace OpenmeteoWPF.Model
{
    public class Hetnapos
    {
        public Hourly hourly { get; set; }

        public Hetnapos(Hourly hourly)
        {
            this.hourly = hourly;
        }
    }
    public class Hourly
    {
        public List<String> time { get; set; }
        public List<int> temperature_2m { get; set; }

        public List<double> precipitation { get; set; }
    }
}
