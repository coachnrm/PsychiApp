using System;
using System.Collections.Generic;
using System.Text;

namespace PsychiApp.Models
{
    public class MentalHealthSurveyResult
    {
        // ผู้ประเมิน
        public string UserId { get; set; } = "";
        public string Assessor { get; set; } = "";
        public string Gender { get; set; } = "";
        public int Age { get; set; }
        public string Address { get; set; } = "";

        // Happiness
        public int HappinessScore { get; set; } // 1..10

        // RQ
        public int Rq1 { get; set; }
        public int Rq2 { get; set; }
        public int Rq3 { get; set; }

        // Burnout
        public int B1 { get; set; }
        public int B2 { get; set; }
        public int B3 { get; set; }

        // ST-5
        public int St1 { get; set; }
        public int St2 { get; set; }
        public int St3 { get; set; }
        public int St4 { get; set; }
        public int St5 { get; set; }

        // 2Q+
        public bool Q11 { get; set; }
        public bool Q12 { get; set; }
        public bool Q21 { get; set; }


        // 8Q
        public bool E8Q1 { get; set; }
        public bool E8Q2 { get; set; }
        public bool E8Q3 { get; set; }
        public bool E8Q4 { get; set; }
        public bool E8Q5 { get; set; }
        public bool E8Q6 { get; set; }
        public bool E8Q7 { get; set; }
        public bool E8Q8 { get; set; }

    }
}
