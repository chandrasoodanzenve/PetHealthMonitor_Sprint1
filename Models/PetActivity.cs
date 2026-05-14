using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2basics.Models
{
    public class PetActivity
    {
            public string PetName { get; set; }
            public string ActivityType { get; set; } // Eating, Sleeping, Playing

            private int _healthScore;
            public int HealthScore
            {

                get { return _healthScore; }

                set
                {
                    if (value > 100) _healthScore = 100;
                    else if (value < 0) _healthScore = 0;
                    else _healthScore = value;
                }
            }

            public string Breed { get; set; }

            public double Weight { get; set; }
            public DateTime LogTime { get; set; }
        
    }
}
