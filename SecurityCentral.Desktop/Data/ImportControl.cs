using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Data
{

    public class ImportControl
    {
        public string Number { get; set; } = "";       // Číslo
        public string Title { get; set; } = "";        // Název
        public string Description { get; set; } = "";  // Opatření
        public string Group { get; set; } = "";        // Skupina

        // Statická metoda pro načtení dat z CSV
        public static List<ImportControl> ParseFromCSV(string data)
        {
            var config = new CsvConfiguration(new CultureInfo("cs-CZ"))
            {
                Encoding = Encoding.UTF8,
                TrimOptions = TrimOptions.Trim,
                HasHeaderRecord = true,
                HeaderValidated = null,
                Delimiter = ","
            };
            using var reader = new StringReader(data);
            using var csv = new CsvReader(reader, config);

            // Mapování českých názvů sloupců na anglické vlastnosti
            csv.Context.RegisterClassMap<SecurityMeasureMap>();

            return new List<ImportControl>(csv.GetRecords<ImportControl>());
        }

        // Mapování názvů sloupců
        private sealed class SecurityMeasureMap : ClassMap<ImportControl>
        {
            public SecurityMeasureMap()
            {
                Map(m => m.Number).Name("Číslo");
                Map(m => m.Title).Name("Název");
                Map(m => m.Description).Name("Opatření");
                Map(m => m.Group).Name("Skupina");
            }
        }
    }

}
