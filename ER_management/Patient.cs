using System;
using System.Collections.Generic;

namespace ER_management
{
    public class Patient
    {
        public string Name { get; set; }
        public string NationalId { get; set; }
        public int Age { get; set; }
        public string BloodType { get; set; }
        public int Seriousness { get; set; } 
        public string Status { get; set; }
        public string Prescription { get; set; }

        public Patient()
        {
            Status = "في الانتظار";
            Prescription = "لا يوجد";
        }

        public Patient(string name, string nationalId, int age, string bloodType, int seriousness, string status = "في الانتظار", string prescription = "لا يوجد")
        {
            Name = name;
            NationalId = nationalId;
            Age = age;
            BloodType = bloodType;
            Seriousness = seriousness;
            Status = status;
            Prescription = prescription;
        }

        public bool IsWaiting()
        {
            return !string.IsNullOrWhiteSpace(Status)
                && (Status.Contains("في الانتظار") || Status.Contains("طارئة"));
        }

        public string ToFileLine()
        {
            string safeName = (Name ?? "").Replace(",", " ").Trim();
            string safeStatus = (Status ?? "في الانتظار").Replace(",", " ").Trim();
            string safePrescription = (Prescription ?? "لا يوجد")
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Replace(",", " ")
                .Trim();

            return $"{safeName},{NationalId},{Age},{BloodType},{Seriousness},{safeStatus},{safePrescription}";
        }

        public static Patient FromFileLine(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            string[] parts = line.Split(',');
            if (parts.Length < 7)
                return null;

            int.TryParse(parts[2].Trim(), out int age);
            int.TryParse(parts[4].Trim(), out int seriousness);
            if (seriousness < 1 || seriousness > 5)
                seriousness = 3;

            string prescription = parts[6].Trim();
            int newlineIdx = prescription.IndexOfAny(new[] { '\r', '\n' });
            if (newlineIdx >= 0)
                prescription = prescription.Substring(0, newlineIdx).Trim();

            return new Patient(
                name: parts[0].Trim(),
                nationalId: parts[1].Trim(),
                age: age,
                bloodType: parts[3].Trim(),
                seriousness: seriousness,
                status: parts[5].Trim(),
                prescription: string.IsNullOrWhiteSpace(prescription) ? "لا يوجد" : prescription
            );
        }

        public static List<Patient> ParseMultipleFromLine(string rawLine)
        {
            List<Patient> results = new List<Patient>();
            if (string.IsNullOrWhiteSpace(rawLine))
                return results;

            string[] parts = rawLine.Split(',');
            if (parts.Length < 7)
                return results;

            int i = 0;
            while (i + 6 < parts.Length)
            {
                string name = parts[i].Trim();
                string nationalId = parts[i + 1].Trim();
                int.TryParse(parts[i + 2].Trim(), out int age);
                string bloodType = parts[i + 3].Trim();
                int.TryParse(parts[i + 4].Trim(), out int seriousness);
                if (seriousness < 1 || seriousness > 5) seriousness = 3;
                string status = parts[i + 5].Trim();

                string rxPart = parts[i + 6].Trim();
                string prescription = rxPart;
                string nextName = null;

                if (i + 7 < parts.Length)
                {
                    int lastSpace = rxPart.LastIndexOf(' ');
                    if (lastSpace > 0)
                    {
                        prescription = rxPart.Substring(0, lastSpace).Trim();
                        nextName = rxPart.Substring(lastSpace + 1).Trim();
                    }
                }

                results.Add(new Patient(
                    name: name,
                    nationalId: nationalId,
                    age: age,
                    bloodType: bloodType,
                    seriousness: seriousness,
                    status: status,
                    prescription: string.IsNullOrWhiteSpace(prescription) ? "لا يوجد" : prescription
                ));

                if (nextName != null && i + 7 < parts.Length)
                {
                    parts[i + 6] = nextName;
                    i += 6;
                }
                else
                {
                    break;
                }
            }

            return results;
        }
    }
}