using System;
using System.Collections.Generic;

namespace ER_management
{
    public class PatientArchive
    {
        private Patient[] sortedPatients;
        public int Count { get; private set; }

        public PatientArchive(int capacity = 10000)
        {
            int initialSize = capacity > 0 ? capacity : 1000;
            sortedPatients = new Patient[initialSize];
            Count = 0;
        }

        public void Clear()
        {
            Array.Clear(sortedPatients, 0, Count);
            Count = 0;
        }

        private void EnsureCapacity(int minCapacity)
        {
            if (sortedPatients.Length >= minCapacity)
                return;

            int newSize = sortedPatients.Length == 0 ? 1000 : sortedPatients.Length * 2;
            if (newSize < minCapacity)
                newSize = minCapacity;

            Array.Resize(ref sortedPatients, newSize);
        }
        public void InsertOrUpdateSorted(Patient p)
        {
            if (p == null || string.IsNullOrWhiteSpace(p.NationalId))
                throw new ArgumentException("بيانات المريض أو الرقم القومي غير صالحة.");

            Patient existing = BinarySearchByNationalId(p.NationalId);
            if (existing != null)
            {
                existing.Name = p.Name;
                existing.Age = p.Age;
                existing.BloodType = p.BloodType;
                existing.Seriousness = p.Seriousness;
                existing.Status = p.Status;
                existing.Prescription = p.Prescription;
                return;
            }
            EnsureCapacity(Count + 1);

            int i = Count - 1;
            while (i >= 0 && string.Compare(sortedPatients[i].NationalId, p.NationalId, StringComparison.Ordinal) > 0)
            {
                sortedPatients[i + 1] = sortedPatients[i];
                i--;
            }
            sortedPatients[i + 1] = p;
            Count++;
        }
        public bool RemoveByNationalId(string targetNationalId)
        {
            if (string.IsNullOrWhiteSpace(targetNationalId) || Count == 0)
                return false;

            int low = 0;
            int high = Count - 1;
            int foundIndex = -1;

            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                int comparison = string.Compare(sortedPatients[mid].NationalId, targetNationalId, StringComparison.Ordinal);

                if (comparison == 0)
                {
                    foundIndex = mid;
                    break;
                }
                else if (comparison < 0)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            if (foundIndex == -1)
                return false;

            for (int i = foundIndex; i < Count - 1; i++)
            {
                sortedPatients[i] = sortedPatients[i + 1];
            }

            sortedPatients[Count - 1] = null;
            Count--;
            return true;
        }
        public Patient BinarySearchByNationalId(string targetNationalId)
        {
            if (string.IsNullOrWhiteSpace(targetNationalId) || Count == 0)
                return null;

            int low = 0;
            int high = Count - 1;

            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                int comparison = string.Compare(sortedPatients[mid].NationalId, targetNationalId, StringComparison.Ordinal);

                if (comparison == 0)
                    return sortedPatients[mid];
                else if (comparison < 0)
                    low = mid + 1;
                else
                    high = mid - 1;
            }
            return null;
        }
        public List<Patient> LinearSearchPartial(string query)
        {
            List<Patient> results = new List<Patient>();
            if (string.IsNullOrWhiteSpace(query))
                return GetAllPatients();

            string trimmedQuery = query.Trim();
            for (int i = 0; i < Count; i++)
            {
                string natId = sortedPatients[i].NationalId ?? "";
                string name = sortedPatients[i].Name ?? "";

                if (natId.IndexOf(trimmedQuery, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    name.IndexOf(trimmedQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(sortedPatients[i]);
                }
            }
            return results;
        }
        public List<Patient> GetAllPatients()
        {
            List<Patient> list = new List<Patient>(Count);
            for (int i = 0; i < Count; i++)
                list.Add(sortedPatients[i]);
            return list;
        }
    }
}