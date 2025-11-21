using CsvHelper.Configuration;
using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecurityCentral.Desktop.Data
{
    public class ImportProbability
    {
        public string Group { get; set; } = string.Empty;
        public string Threat { get; set; } = string.Empty;
        public string Vulnerability { get; set; } = string.Empty;
        public int Value { get; set; } = 0;
        public string Description { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public ImportProbability() { }
        public ImportProbability(string group, string threat, string vulnerability, int value, string description, string note)
        {
            Group = group;
            Threat = threat;
            Vulnerability = vulnerability;
            Value = value;
            Description = description;
            Note = note;
        }
        // Statická metoda pro načtení dat z CSV
        public static List<ImportProbability> ParseFromCSV(string data)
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
            csv.Context.RegisterClassMap<CsvMap>();

            return new List<ImportProbability>(csv.GetRecords<ImportProbability>());
        }

        // Mapování názvů sloupců
        private sealed class CsvMap : ClassMap<ImportProbability>
        {
            public CsvMap()
            {
                Map(m => m.Group).Name("Skupina");
                Map(m => m.Threat).Name("Hrozba");
                Map(m => m.Vulnerability).Name("Zranitelnost");
                Map(m => m.Value).Name("Pravděpodobnost");
                Map(m => m.Description).Name("Zdůvodnění");
                Map(m => m.Note).Name("Poznámky");
            }
        }

    }
}
