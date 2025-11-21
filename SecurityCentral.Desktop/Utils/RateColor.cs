using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Utils
{
    public class RateColor
    {
        public static string GetProbabilityRateTD(string rate)
        {
            switch (rate)
            {
                case "1":
                    return "<td style=\"background-color: lightgreen; text-align:center;\" >1</td>";
                case "2":
                    return "<td style=\"background-color: LightGoldenRodYellow; text-align:center;\">2</td>";
                case "3":
                    return "<td style=\"background-color: lightsalmon; text-align:center;\">3</td>";
                case "4":
                    return "<td style=\"background-color: lightpink; text-align:center;\">4</td>";
                case "5":
                    return "<td style=\"background-color: lightcoral; text-align:center;\">5</td>";
                default:
                    return $"<td style=\"text-align:center;\">{rate}</td>"; 
            }
        }
        public static string GetProbabilityTextRateTD(string rate)
        {
            switch (rate)
            {
                case "1":
                    return "<td style=\"background-color: lightgreen;\" >1 - Velmi nízká</td>";
                case "2":
                    return "<td style=\"background-color: LightGoldenRodYellow;\">2 - Nízká</td>";
                case "3":
                    return "<td style=\"background-color: lightsalmon;\">3 - Střední</td>";
                case "4":
                    return "<td style=\"background-color: lightpink;\">4 - Vysoká</td>";
                case "5":
                    return "<td style=\"background-color: lightcoral;\">5 - Kritická</td>";
                default:
                    return $"<td>{rate}</td>";
            }
        }

        public static string GetImpactTextRateTD(string rate)
        {
            switch (rate)
            {
                case "1":
                    return "<td style=\"background-color: lightgreen;\" >1 - Nízký</td>";
                case "2":
                    return "<td style=\"background-color: LightGoldenRodYellow;\">2 - Střední</td>";
                case "3":
                    return "<td style=\"background-color: lightsalmon;\">3 - Vysoký</td>";
                case "4":
                    return "<td style=\"background-color: lightpink;\">4 - Kritický</td>";
                 default:
                    return $"<td style=\"text-align:center;\">{rate}</td>";
            }
        }
        public static string GetRiskLevelTextRateTD(int rate)
        {
            if (rate > 48) return $"<td style=\"background-color: lightpink;\">{rate} - Kritická</td>";
            if (rate > 24) return $"<td style=\"background-color: lightsalmon;\">{rate} - Vysoká</td>";
            if (rate > 8) return $"<td style=\"background-color: LightGoldenRodYellow;\">{rate} - Střední</td>";
            return $"<td style=\"background-color: lightgreen;\">{rate} - Nízká</td>";
        }
    }
}
