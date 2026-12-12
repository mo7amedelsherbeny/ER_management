using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ER_management
{
    public partial class pharmacy : Form
    {
        private class PharmacyOrder
        {
            public string NationalId { get; set; }
            public string PatientName { get; set; }
            public int Age { get; set; }
            public string ProcedureType { get; set; }
            public string Notes { get; set; }
            public string Status { get; set; }

            public string ToFileLine()
            {
                string safeName = (PatientName ?? "").Replace(",", " ").Trim();
                string safeProc = (ProcedureType ?? "").Replace(",", " ").Trim();
                string safeNotes = (Notes ?? "بدون ملاحظات")
                    .Replace("\r", " ")
                    .Replace("\n", " ")
                    .Replace(",", " ")
                    .Trim();

                return $"{NationalId},{safeName},{Age},{safeProc},{safeNotes},{Status}";
            }

            public static PharmacyOrder FromFileLine(string line)
            {
                if (string.IsNullOrWhiteSpace(line))
                    return null;

                string[] parts = line.Split(',');
                if (parts.Length < 6)
                    return null;

                int.TryParse(parts[2].Trim(), out int age);
                return new PharmacyOrder
                {
                    NationalId = parts[0].Trim(),
                    PatientName = parts[1].Trim(),
                    Age = age,
                    ProcedureType = parts[3].Trim(),
                    Notes = parts[4].Trim(),
                    Status = parts[5].Trim()
                };
            }
        }

        private readonly string dataFolderPath;
        private readonly string pharmacyQueueFilePath;
        private readonly string patientDataFilePath;

        private readonly LinkedQueue<PharmacyOrder> waitingOrdersQueue = new LinkedQueue<PharmacyOrder>();
        private readonly PatientArchive archive = new PatientArchive(10000);

        private List<PharmacyOrder> allOrders = new List<PharmacyOrder>();
        private PharmacyOrder currentOrder = null;
        private int availableStock = 100;

        public pharmacy()
        {
            InitializeComponent();

            dataFolderPath = Path.Combine(Application.StartupPath, "data");
            pharmacyQueueFilePath = Path.Combine(dataFolderPath, "pharmacy_queue.txt");
            patientDataFilePath = Path.Combine(dataFolderPath, "patient_data.txt");

            this.Load += Pharmacy_Load;
            Examination_room.Click += Examination_room_Click;
            bunifuThinButton23.Click += Btn_DeliverOrNext_Click;
            bunifuThinButton21.Click += Btn_SwitchUser_Click;
            bunifuThinButton22.Click += Btn_Logout_Click;

        }

        private void Pharmacy_Load(object sender, EventArgs e)
        {
            EnsureFiles();
            ReloadPharmacyData();
        }

        private void EnsureFiles()
        {
            if (!Directory.Exists(dataFolderPath))
                Directory.CreateDirectory(dataFolderPath);

            if (!File.Exists(pharmacyQueueFilePath))
                File.WriteAllText(pharmacyQueueFilePath, "");

            if (!File.Exists(patientDataFilePath))
                File.WriteAllText(patientDataFilePath, "");
        }

        private void ReloadPharmacyData()
        {
            EnsureFiles();
            allOrders = new List<PharmacyOrder>();
            waitingOrdersQueue.Clear();
            archive.Clear();

            foreach (string pLine in File.ReadAllLines(patientDataFilePath))
            {
                foreach (Patient p in Patient.ParseMultipleFromLine(pLine))
                {
                    if (p != null)
                        archive.InsertOrUpdateSorted(p);
                }
            }

            foreach (string line in File.ReadAllLines(pharmacyQueueFilePath))
            {
                PharmacyOrder order = PharmacyOrder.FromFileLine(line);
                if (order == null) continue;

                allOrders.Add(order);
                if (order.Status == "قيد الصرف")
                {
                    waitingOrdersQueue.Enqueue(order);
                }
            }

            List<PharmacyOrder> pendingList = waitingOrdersQueue.ToList();
            currentOrder = pendingList.FirstOrDefault();

            UpdateCurrentOrderUI();
            UpdateGridAndCounters(pendingList);
        }

        private void SaveOrdersToFile()
        {
            File.WriteAllLines(pharmacyQueueFilePath, allOrders.Select(o => o.ToFileLine()));
        }

        private void UpdatePatientStatusInMainFile(string nationalId, string newStatus)
        {
            if (!File.Exists(patientDataFilePath)) return;

            List<Patient> patients = new List<Patient>();
            foreach (string line in File.ReadAllLines(patientDataFilePath))
            {
                foreach (Patient p in Patient.ParseMultipleFromLine(line))
                {
                    if (p != null)
                    {
                        if (p.NationalId == nationalId)
                            p.Status = newStatus;
                        patients.Add(p);
                    }
                }
            }

            File.WriteAllLines(patientDataFilePath, patients.Select(p => p.ToFileLine()));
        }
        private void UpdateCurrentOrderUI()
        {
            if (currentOrder != null)
            {
                lbl_pharm_patient_name.Text = currentOrder.PatientName;
                lbl_pharm_prescription.Text = currentOrder.ProcedureType;
                lbl_pharm_notes.Text = currentOrder.Notes;
            }
            else
            {
                lbl_pharm_patient_name.Text = "لا يوجد";
                lbl_pharm_prescription.Text = "-";
                lbl_pharm_notes.Text = "-";
            }
        }

        private void UpdateGridAndCounters(List<PharmacyOrder> pendingList)
        {
            dataGridView1.Rows.Clear();

            int seq = 1;
            foreach (var order in pendingList)
            {
                dataGridView1.Rows.Add(seq++, order.PatientName, order.Age, order.Status);
            }

            label17.Text = pendingList.Count.ToString();
            label15.Text = Math.Max(0, availableStock).ToString();
        }

        private void Btn_DeliverOrNext_Click(object sender, EventArgs e)
        {
            if (waitingOrdersQueue.IsEmpty())
            {
                MessageBox.Show("مفيش مرضي دلوقتي", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (availableStock <= 0)
            {
                MessageBox.Show("مفيش اديه", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PharmacyOrder dequeuedOrder = waitingOrdersQueue.Dequeue();
            PharmacyOrder target = allOrders.FirstOrDefault(o =>
                o.NationalId == dequeuedOrder.NationalId && o.Status == "قيد الصرف");

            if (target != null)
            {
                target.Status = "تم الصرف";
                availableStock = Math.Max(0, availableStock - 1);
                SaveOrdersToFile();
                UpdatePatientStatusInMainFile(target.NationalId, "تم الصرف");
            }

            MessageBox.Show($"تم صرف الدواء للمريض: {dequeuedOrder.PatientName}", "تم الصرف", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ReloadPharmacyData();
        }

        private void Examination_room_Click(object sender, EventArgs e)
        {
            ReloadPharmacyData();
            bunifuGradientPanel2.Focus();
        }

        private void Wating_list_Click(object sender, EventArgs e)
        {
            ReloadPharmacyData();
            dataGridView1.Focus();
        }

        private void Btn_SwitchUser_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
              "هل تريد تبديل المستخدم والعودة لشاشة تسجيل الدخول؟",
              "تبديل المستخدمين",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                DialogResult = DialogResult.Retry;
                Close();
            }
        }
       private void Btn_Logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل أنت متأكد من تسجيل الخروج؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pharmacy_Load_1(object sender, EventArgs e)
        {

        }
    }
}