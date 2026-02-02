using PsychiApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PsychiApp.Stores
{
    public class MentalHealthSurveyStore
    {
        public string UserId { get; set; } = "";
        public string Assessor { get; set; } = "";
        public string Gender { get; set; } = "";
        public string Age { get; set; } = "";
        public string Address { get; set; } = "";

        public int? HappinessScore { get; set; }

        // ✅ RQ (Resilience)
        public int? Rq1 { get; set; }
        public int? Rq2 { get; set; }
        public int? Rq3 { get; set; }
        public int? ResilienceScore { get; set; } // total = Rq1+Rq2+Rq3

        // ✅ Burnout (3 ข้อ + รวม)
        public int? B1 { get; set; }
        public int? B2 { get; set; }
        public int? B3 { get; set; }
        public int? BurnoutScore { get; set; }

        // ✅ ST-5 (5 ข้อ + รวม)
        public int? St1 { get; set; }
        public int? St2 { get; set; }
        public int? St3 { get; set; }
        public int? St4 { get; set; }
        public int? St5 { get; set; }
        public int? StressScore { get; set; }

        // ✅ 2Q+ (ตอบใช่/ไม่ใช่)
        public bool? Q11 { get; set; }
        public bool? Q12 { get; set; }
        public bool? Q21 { get; set; } // คำถามฆ่าตัวตาย (แสดงผลได้ด้วย แต่คะแนน 2Q ใช้แค่ Q11,Q12)

        // ✅ คะแนนรวม 2Q (0..2) ใช่=1 ไม่ใช่=0 (นับเฉพาะ Q11,Q12)
        public int? TwoQScore { get; set; }

        // ✅ 9Q (0..3 each)
        public int? Nq1 { get; set; }
        public int? Nq2 { get; set; }
        public int? Nq3 { get; set; }
        public int? Nq4 { get; set; }
        public int? Nq5 { get; set; }
        public int? Nq6 { get; set; }
        public int? Nq7 { get; set; }
        public int? Nq8 { get; set; }
        public int? Nq9 { get; set; }

        public int? NineQScore { get; set; } // 0..27

        // 8Q (เก็บเป็น 0/1 ตามที่ต้องการ)
        public int? E8Q1 { get; set; }
        public int? E8Q2 { get; set; }
        public int? E8Q3 { get; set; }
        public int? E8Q4 { get; set; }
        public int? E8Q5 { get; set; }
        public int? E8Q6 { get; set; }
        public int? E8Q7 { get; set; }
        public int? E8Q8 { get; set; }

        public int? EightQScore { get; set; }


        public void Reset()
        {
            UserId = Assessor = Gender = Age = Address = "";
            HappinessScore = null;

            Rq1 = Rq2 = Rq3 = null;
            ResilienceScore = null;

            B1 = B2 = B3 = null;
            BurnoutScore = null;

            // ✅ reset ST-5
            St1 = St2 = St3 = St4 = St5 = null;
            StressScore = null;

            Q11 = Q12 = Q21 = null;
            TwoQScore = null;
        }
    }
}
