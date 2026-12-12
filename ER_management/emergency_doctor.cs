using Bunifu.Framework.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ER_management
{
    public partial class emergency_doctor : Form
    {
        private struct DoctorActionSnapshot
        {
            public string ActionType;
            public string NationalId;
            public string PatientName;
            public int Age;
            public int Seriousness;
            public string ProcedureType;
            public string Notes;
            public string PharmacyLine;
        }

        private const int TotalEmergencyBeds = 150;

        private readonly string dataFolderPath;
        private readonly string patientsFilePath;
        private readonly string proceduresFilePath;
        private readonly string pharmacyFilePath;

        private readonly PatientArchive patientArchive = new PatientArchive(10000);
        private readonly StablePriorityQueue receptionQueue = new StablePriorityQueue();
        private readonly LinkedQueue<string> pharmacyQueue = new LinkedQueue<string>();
        private readonly CustomStack<DoctorActionSnapshot> undoStack = new CustomStack<DoctorActionSnapshot>();
        private readonly CustomStack<DoctorActionSnapshot> redoStack = new CustomStack<DoctorActionSnapshot>();

        private List<Patient> allPatients = new List<Patient>();
        private Patient currentPatient = null;

        public emergency_doctor()
        {
            InitializeComponent();

            dataFolderPath = Path.Combine(Application.StartupPath, "data");
            patientsFilePath = Path.Combine(dataFolderPath, "patient_data.txt");
            proceduresFilePath = Path.Combine(dataFolderPath, "medical_history.txt");
            pharmacyFilePath = Path.Combine(dataFolderPath, "pharmacy_queue.txt");

            Procedure_notes_textbox.Enter += Procedure_notes_textbox_Enter;
            Procedure_notes_textbox.Leave += Procedure_notes_textbox_Leave;

            btn_Call_next_patient.Click += Btn_Call_next_patient_Click;
            btn_Call_next_patient2.Click += Btn_Call_next_patient_Click;

            btn_Recording_procedure.Click += Btn_Recording_procedure_Click;
            btn_Referral_to_pharmacy.Click += Btn_Referral_to_pharmacy_Click;
        }

        private static string SanitizeCsv(string input, string fallback = "")
        {
            string val = string.IsNullOrWhiteSpace(input) ? fallback : input;
            return val.Replace("\r", " ")
                      .Replace("\n", " ")
                      .Replace(",", " ")
                      .Trim();
        }

        private void emergency_doctor_Load(object sender, EventArgs e)
        {
            EnsureStorageFiles();
            ShowExaminationRoom();

            SetNotesPlaceholder();
            proceduretype_combobox.DataSource = Enum.GetValues(typeof(ProcedureType));

            ReloadAllFromFile();
        }

        private void EnsureStorageFiles()
        {
            if (!Directory.Exists(dataFolderPath))
                Directory.CreateDirectory(dataFolderPath);

            if (!File.Exists(patientsFilePath)) File.WriteAllText(patientsFilePath, "");
            if (!File.Exists(proceduresFilePath)) File.WriteAllText(proceduresFilePath, "");
            if (!File.Exists(pharmacyFilePath)) File.WriteAllText(pharmacyFilePath, "");
        }

        private void ReloadAllFromFile()
        {
            EnsureStorageFiles();
            allPatients = new List<Patient>();
            patientArchive.Clear();
            receptionQueue.Clear();

            foreach (string line in File.ReadAllLines(patientsFilePath))
            {
                List<Patient> parsedList = Patient.ParseMultipleFromLine(line);
                foreach (Patient p in parsedList)
                {
                    if (p == null) continue;
                    allPatients.Add(p);
                    patientArchive.InsertOrUpdateSorted(p);
                }
            }

            foreach (var p in allPatients.Where(x => x.IsWaiting()))
            {
                receptionQueue.Enqueue(p);
            }

            currentPatient = allPatients.FirstOrDefault(x => x.Status == "في الكشف");
            UpdateCurrentPatientUI();
            UpdateWaitingGridAndCounters();
        }

        private void SaveAllPatientsToFile()
        {
            File.WriteAllLines(patientsFilePath, allPatients.Select(p => p.ToFileLine()));
        }

        public Patient SearchPatientByNationalId(string nationalId)
        {
            return patientArchive.BinarySearchByNationalId(nationalId);
        }

        public void UndoLastAction()
        {
            if (undoStack.IsEmpty)
            {
                MessageBox.Show("لا يوجد إجراء للتراجع عنه.", "Undo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DoctorActionSnapshot snap = undoStack.Pop();
            redoStack.Push(snap);

            Patient target = allPatients.FirstOrDefault(x => x.NationalId == snap.NationalId);
            if (target != null)
            {
                target.Status = "في الكشف";
                SaveAllPatientsToFile();
            }

            ReloadAllFromFile();
            MessageBox.Show($"تم التراجع عن إجراء المريض: {snap.PatientName}", "Undo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void RedoLastAction()
        {
            if (redoStack.IsEmpty)
            {
                MessageBox.Show("لا يوجد إجراء لإعادته.", "Redo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DoctorActionSnapshot snap = redoStack.Pop();
            undoStack.Push(snap);

            Patient target = allPatients.FirstOrDefault(x => x.NationalId == snap.NationalId);
            if (snap.ActionType == "Procedure")
            {
                string log = $"{SanitizeCsv(snap.NationalId)},{SanitizeCsv(snap.PatientName)},{SanitizeCsv(snap.ProcedureType)},{SanitizeCsv(snap.Notes, "بدون ملاحظات")},{DateTime.Now:yyyy-MM-dd HH:mm}";
                File.AppendAllText(proceduresFilePath, log + Environment.NewLine);
                if (target != null)
                {
                    target.Status = "تم الكشف";
                    target.Prescription = SanitizeCsv(snap.Notes, "بدون ملاحظات");
                }
            }
            else if (snap.ActionType == "Pharmacy")
            {
                string cleanLine = string.IsNullOrWhiteSpace(snap.PharmacyLine)
                    ? $"{SanitizeCsv(snap.NationalId)},{SanitizeCsv(snap.PatientName)},{snap.Age},{SanitizeCsv(snap.ProcedureType)},{SanitizeCsv(snap.Notes, "بدون ملاحظات")},قيد الصرف"
                    : snap.PharmacyLine;

                pharmacyQueue.Enqueue(cleanLine);
                File.AppendAllText(pharmacyFilePath, cleanLine + Environment.NewLine);
                if (target != null)
                {
                    target.Status = "محول للصيدلية";
                    target.Prescription = SanitizeCsv(snap.Notes, "بدون ملاحظات");
                }
            }

            SaveAllPatientsToFile();
            ReloadAllFromFile();
            MessageBox.Show($"تم إعادة تنفيذ الإجراء للمريض: {snap.PatientName}", "Redo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowExaminationRoom()
        {
            waiting_list_panel.Hide();
            examination_room_panel.Location = new Point(0, 0);
            examination_room_panel.Size = new Size(this.ClientSize.Width - bunifuGradientPanel1.Width, this.ClientSize.Height);
            examination_room_panel.Show();
            examination_room_panel.BringToFront();
        }

        private void ShowWaitingList()
        {
            ReloadAllFromFile();
            examination_room_panel.Hide();
            waiting_list_panel.Location = new Point(0, 0);
            waiting_list_panel.Size = new Size(this.ClientSize.Width - bunifuGradientPanel1.Width, this.ClientSize.Height);
            waiting_list_panel.Show();
            waiting_list_panel.BringToFront();
        }

        private void Examination_room_Click_1(object sender, EventArgs e)
        {
            if (!examination_room_panel.Visible)
                ShowExaminationRoom();
            else
                examination_room_panel.Hide();
        }

        private void wating_list_Click(object sender, EventArgs e)
        {
            if (!waiting_list_panel.Visible)
                ShowWaitingList();
            else
                waiting_list_panel.Hide();
        }

        private void UpdateWaitingGridAndCounters()
        {
            dataGridView_wating_list.Rows.Clear();

            List<Patient> orderedWaiting = receptionQueue.GetAllSorted()
                .OrderByDescending(p => p.Seriousness)
                .ToList();

            int index = 1;
            foreach (var p in orderedWaiting)
            {
                dataGridView_wating_list.Rows.Add(index++, p.Name, p.Age, p.Seriousness, p.NationalId, p.Status);
            }

            int criticalCount = orderedWaiting.Count(p => p.Seriousness >= 4);
            int occupiedBeds = allPatients.Count(p => p.Status == "في الكشف" || p.Status == "محجوز");

            lbl_totalwating.Text = orderedWaiting.Count.ToString();
            label9.Text = criticalCount.ToString();
            label17.Text = criticalCount.ToString();
            lbl_totalbeds.Text = Math.Max(0, TotalEmergencyBeds - occupiedBeds).ToString();
        }

        private void UpdateCurrentPatientUI()
        {
            if (currentPatient != null)
            {
                lbl_patientname.Text = currentPatient.Name;
                lbl_paitient_age.Text = currentPatient.Age.ToString();
                lbl_blood_type.Text = currentPatient.BloodType;
                lbl_Patient_degreeofDanger.Text = currentPatient.Seriousness.ToString();
            }
            else
            {
                lbl_patientname.Text = "لا يوجد";
                lbl_paitient_age.Text = "-";
                lbl_blood_type.Text = "-";
                lbl_Patient_degreeofDanger.Text = "-";
            }
        }

        private void Btn_Call_next_patient_Click(object sender, EventArgs e)
        {
            if (currentPatient != null)
            {
                MessageBox.Show("يوجد مريض بالفعل داخل غرفة الكشف! سجل الإجراء أو حوّله للصيدلية أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Patient nextPatient = receptionQueue.Dequeue();
            if (nextPatient == null)
            {
                MessageBox.Show("طابور الانتظار فارغ حالياً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Patient target = allPatients.FirstOrDefault(x => x.NationalId == nextPatient.NationalId);
            if (target != null)
            {
                target.Status = "في الكشف";
                SaveAllPatientsToFile();
            }

            ReloadAllFromFile();
            ShowExaminationRoom();
        }

        private void Btn_Recording_procedure_Click(object sender, EventArgs e)
        {
            if (currentPatient == null)
            {
                MessageBox.Show("لا يوجد مريض حالي في غرفة الكشف!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string procType = SanitizeCsv(proceduretype_combobox.SelectedItem?.ToString());
            string rawNotes = Procedure_notes_textbox.Text == "اكتب ملاحظات الإجراء..." ? "بدون ملاحظات" : Procedure_notes_textbox.Text;
            string notes = SanitizeCsv(rawNotes, "بدون ملاحظات");

            string recordLine = $"{SanitizeCsv(currentPatient.NationalId)},{SanitizeCsv(currentPatient.Name)},{procType},{notes},{DateTime.Now:yyyy-MM-dd HH:mm}";
            File.AppendAllText(proceduresFilePath, recordLine + Environment.NewLine);

            undoStack.Push(new DoctorActionSnapshot
            {
                ActionType = "Procedure",
                NationalId = currentPatient.NationalId,
                PatientName = currentPatient.Name,
                Age = currentPatient.Age,
                Seriousness = currentPatient.Seriousness,
                ProcedureType = procType,
                Notes = notes
            });
            redoStack.Clear();

            Patient target = allPatients.FirstOrDefault(x => x.NationalId == currentPatient.NationalId);
            if (target != null)
            {
                target.Status = "تم الكشف";
                target.Prescription = notes;
                SaveAllPatientsToFile();
            }

            MessageBox.Show("تم تسجيل الإجراء الطبي بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetNotesAndReload();
        }

        private void Btn_Referral_to_pharmacy_Click(object sender, EventArgs e)
        {
            if (currentPatient == null)
            {
                MessageBox.Show("لا يوجد مريض حالي لتحويله للصيدلية!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string procType = SanitizeCsv(proceduretype_combobox.SelectedItem?.ToString());
            string rawNotes = Procedure_notes_textbox.Text == "اكتب ملاحظات الإجراء..." ? "بدون ملاحظات" : Procedure_notes_textbox.Text;
            string notes = SanitizeCsv(rawNotes, "بدون ملاحظات");

            string pharmacyLine = $"{SanitizeCsv(currentPatient.NationalId)},{SanitizeCsv(currentPatient.Name)},{currentPatient.Age},{procType},{notes},قيد الصرف";
            pharmacyQueue.Enqueue(pharmacyLine);
            File.AppendAllText(pharmacyFilePath, pharmacyLine + Environment.NewLine);

            undoStack.Push(new DoctorActionSnapshot
            {
                ActionType = "Pharmacy",
                NationalId = currentPatient.NationalId,
                PatientName = currentPatient.Name,
                Age = currentPatient.Age,
                Seriousness = currentPatient.Seriousness,
                ProcedureType = procType,
                Notes = notes,
                PharmacyLine = pharmacyLine
            });
            redoStack.Clear();

            Patient target = allPatients.FirstOrDefault(x => x.NationalId == currentPatient.NationalId);
            if (target != null)
            {
                target.Status = "محول للصيدلية";
                target.Prescription = notes;
                SaveAllPatientsToFile();
            }

            MessageBox.Show("تم تحويل المريض إلى الصيدلية بنجاح.", "تحويل للصيدلية", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetNotesAndReload();
        }

        private void ResetNotesAndReload()
        {
            Procedure_notes_textbox.Text = "";
            SetNotesPlaceholder();
            ReloadAllFromFile();
        }

        private void SetNotesPlaceholder()
        {
            if (string.IsNullOrWhiteSpace(Procedure_notes_textbox.Text))
            {
                Procedure_notes_textbox.Text = "اكتب ملاحظات الإجراء...";
                Procedure_notes_textbox.ForeColor = Color.Gray;
            }
        }

        private void Procedure_notes_textbox_Enter(object sender, EventArgs e)
        {
            if (Procedure_notes_textbox.Text == "اكتب ملاحظات الإجراء...")
            {
                Procedure_notes_textbox.Text = "";
                Procedure_notes_textbox.ForeColor = Color.Black;
            }
        }

        private void Procedure_notes_textbox_Leave(object sender, EventArgs e)
        {
            SetNotesPlaceholder();
        }

        private void bunifuThinButton24_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل أنت متأكد من تسجيل الخروج؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void bunifuThinButton21_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "خلي بالك لو في حاجة مش متسجلة هتروح، متأكد إنك عاوز تبدل المستخدم؟",
                "تبديل المستخدمين",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DialogResult = DialogResult.Retry;
                Close();
            }
        }

        public enum ProcedureType
        {
            حاله_خطر,
            حاله_متوسطه,
            حاله_بسيطه
        }

    }
}