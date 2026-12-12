using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ER_management
{
    public partial class ReceptionForm : Form
    {
        private StablePriorityQueue triageQueue = new StablePriorityQueue();
        private PatientArchive patientArchive = new PatientArchive();
        private const int TotalBeds = 150;
        private readonly string dataFolder;
        private readonly string patientsFile;
        private readonly string erQueueFile;
        public ReceptionForm()
        {
            InitializeComponent();
            AddIndexColumn(dataGridView_Search_oldpatient);
            this.DoubleBuffered = true;
            dataFolder = Path.Combine(Application.StartupPath, "data");
            patientsFile = Path.Combine(dataFolder, "patient_data.txt");
            erQueueFile = Path.Combine(dataFolder, "ER_queue.txt");
            this.txt_patient_name.KeyDown += MoveNextOnEnter_KeyDown;
            this.txt_patient_nationalnumber.KeyDown += MoveNextOnEnter_KeyDown;
            this.txt_patient_age.KeyDown += MoveNextOnEnter_KeyDown;
            this.combo_patient_bloodtype.KeyDown += MoveNextOnEnter_KeyDown;
            this.combo_patient_degree_of_seriousness.KeyDown += MoveNextOnEnter_KeyDown;
            this.btn_Add_to_waiting_queue1.Click += btn_Add_to_waiting_queue1_Click;
            this.btn_Add_to_waiting_queue2.Click += btn_Add_to_waiting_queue2_Click;
            this.txt_Search_oldpatient.TextChanged += txt_Search_oldpatient_TextChanged;
            this.txt_patient_age.KeyPress += OnlyNumbers_KeyPress;
            this.txt_patient_nationalnumber.KeyPress += OnlyNumbers_KeyPress;
            this.txt_patient_name.KeyPress += OnlyLetters_KeyPress;
        }
        private void ReceptionForm_Load(object sender, EventArgs e)
        {
            reception_table_panel.Visible = false;
            LoadFromFiles();
            RefreshPatientGrid(patientArchive.GetAllPatients());
            UpdateTopCounters();
        }
        private void reception_management_Click(object sender, EventArgs e)
        {
            reception_table_panel.Visible = !reception_table_panel.Visible;
            if (reception_table_panel.Visible)
            {
                LoadFromFiles();
                RefreshPatientGrid(patientArchive.GetAllPatients());
                UpdateTopCounters();
                txt_patient_name.Focus();
            }
        }
        private void LoadFromFiles()
        {
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            patientArchive.Clear();
            if (File.Exists(patientsFile))
            {
                foreach (string line in File.ReadAllLines(patientsFile))
                {
                    string[] d = line.Split(',');
                    if (d.Length >= 6)
                    {
                        string prescription = d.Length >= 7 ? d[6] : "لا يوجد";
                        patientArchive.InsertOrUpdateSorted(
                            new Patient(d[0], d[1], int.Parse(d[2]), d[3], int.Parse(d[4]), d[5], prescription)
                        );
                    }
                }
            }
            triageQueue = new StablePriorityQueue();
            if (File.Exists(erQueueFile))
            {
                foreach (string line in File.ReadAllLines(erQueueFile))
                {
                    string[] d = line.Split(',');
                    if (d.Length >= 6)
                    {
                        string prescription = d.Length >= 7 ? d[6] : "لا يوجد";
                        triageQueue.Enqueue(
                            new Patient(d[0], d[1], int.Parse(d[2]), d[3], int.Parse(d[4]), d[5], prescription)
                        );
                    }
                }
            }
        }
        private void SaveToFiles()
        {
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            List<string> pLines = new List<string>();
            foreach (var p in patientArchive.GetAllPatients())
                pLines.Add($"{p.Name},{p.NationalId},{p.Age},{p.BloodType},{p.Seriousness},{p.Status},{p.Prescription}");
            File.WriteAllLines(patientsFile, pLines);

            List<string> qLines = new List<string>();
            foreach (var p in triageQueue.GetAllSorted())
                qLines.Add($"{p.Name},{p.NationalId},{p.Age},{p.BloodType},{p.Seriousness},{p.Status},{p.Prescription}");
            File.WriteAllLines(erQueueFile, qLines);
        }
        private void OnlyNumbers_KeyPress(object sender, KeyPressEventArgs e)
        {
            Label targetLabel = (sender == txt_patient_nationalnumber)
                ? lbl_Warning_field_empty2
                : lbl_Warning_field_empty3;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                System.Media.SystemSounds.Beep.Play();
                targetLabel.Text = "*مسموح بأرقام فقط هنا";
                targetLabel.Visible = true;
            }
            else
            {
                targetLabel.Visible = false;
            }
        }
        private void OnlyLetters_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                System.Media.SystemSounds.Beep.Play();
                lbl_Warning_field_empty1.Text = "*اسم المريض حروف فقط (بدون أرقام)";
                lbl_Warning_field_empty1.Visible = true;
            }
            else
            {
                lbl_Warning_field_empty1.Visible = false;
            }
        }
        private bool ValidatePatientForm(out int age, out int seriousness)
        {
            age = 0;
            seriousness = 5;
            bool isValid = true;
            if (string.IsNullOrWhiteSpace(txt_patient_name.Text))
            {
                lbl_Warning_field_empty1.Text = "*استني حط اسم المريض";
                lbl_Warning_field_empty1.Visible = true;
                isValid = false;
            }
            else
            {
                lbl_Warning_field_empty1.Visible = false;
            }
            if (string.IsNullOrWhiteSpace(txt_patient_nationalnumber.Text))
            {
                lbl_Warning_field_empty2.Text = "*استني حط الرقم القومي";
                lbl_Warning_field_empty2.Visible = true;
                isValid = false;
            }
            else
            {
                lbl_Warning_field_empty2.Visible = false;
            }
            if (!int.TryParse(txt_patient_age.Text, out age) || age <= 0)
            {
                lbl_Warning_field_empty3.Text = "*استني حط السن";
                lbl_Warning_field_empty3.Visible = true;
                isValid = false;
            }
            else
            {
                lbl_Warning_field_empty3.Visible = false;
            }
            if (combo_patient_bloodtype.SelectedIndex == -1)
            {
                lbl_Warning_field_empty4.Text = "*استني حط فصيلة الدم";
                lbl_Warning_field_empty4.Visible = true;
                isValid = false;
            }
            else
            {
                lbl_Warning_field_empty4.Visible = false;
            }
            if (combo_patient_degree_of_seriousness.SelectedIndex == -1)
            {
                lbl_Warning_field_empty5.Text = "*استني حط درجة الخطورة";
                lbl_Warning_field_empty5.Visible = true;
                isValid = false;
            }
            else
            {
                lbl_Warning_field_empty5.Visible = false;
                seriousness = int.Parse(combo_patient_degree_of_seriousness.SelectedItem.ToString());
            }
            if (!isValid)
                System.Media.SystemSounds.Exclamation.Play();

            return isValid;
        }
        private void btn_Add_to_waiting_queue1_Click(object sender, EventArgs e)
        {
            if (!ValidatePatientForm(out int age, out int seriousness)) return;

            Patient newPatient = new Patient(
                txt_patient_name.Text.Trim(),
                txt_patient_nationalnumber.Text.Trim(),
                age,
                combo_patient_bloodtype.SelectedItem.ToString(),
                seriousness,
                "في الانتظار (خطورة " + seriousness + ")"
            );
            patientArchive.InsertOrUpdateSorted(newPatient);
            triageQueue.Enqueue(newPatient);
            SaveToFiles();
            RefreshPatientGrid(patientArchive.GetAllPatients());
            UpdateTopCounters();
            ClearInputs();
            MessageBox.Show("تم تسجيل المريض وإضافته لطابور الأولوية بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void bunifuThinButton26_Click(object sender, EventArgs e)
        {
            combo_patient_degree_of_seriousness.SelectedItem = "1";
            if (!ValidatePatientForm(out int age, out _)) return;
            Patient emergencyPatient = new Patient(
                txt_patient_name.Text.Trim(),
                txt_patient_nationalnumber.Text.Trim(),
                age,
                combo_patient_bloodtype.SelectedItem.ToString(),
                5,
                "حالة طارئة - أولوية قصوى"
            );
            patientArchive.InsertOrUpdateSorted(emergencyPatient);
            triageQueue.Enqueue(emergencyPatient);
            SaveToFiles();
            RefreshPatientGrid(patientArchive.GetAllPatients());
            UpdateTopCounters();
            ClearInputs();
            MessageBox.Show("تم تحويل الحالة الطارئة فوراً بأولوية قصوى (1).", "حالة طارئة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private void txt_Search_oldpatient_TextChanged(object sender, EventArgs e)
        {
            string query = txt_Search_oldpatient.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                RefreshPatientGrid(patientArchive.GetAllPatients());
                return;
            }

            Patient exactMatch = patientArchive.BinarySearchByNationalId(query);
            if (exactMatch != null)
            {
                RefreshPatientGrid(new List<Patient> { exactMatch });
            }
            else
            {
                RefreshPatientGrid(patientArchive.LinearSearchPartial(query));
            }
        }
        private void btn_Add_to_waiting_queue2_Click(object sender, EventArgs e)
        {
            if (dataGridView_Search_oldpatient.CurrentRow == null)
            {
                MessageBox.Show("اختر مريضاً من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nationalId = dataGridView_Search_oldpatient.CurrentRow.Cells[2].Value?.ToString();
            Patient oldPatient = patientArchive.BinarySearchByNationalId(nationalId);
            if (oldPatient != null)
            {
                oldPatient.Status = "متابعة - في الانتظار";
                triageQueue.Enqueue(oldPatient);
                SaveToFiles();
                RefreshPatientGrid(patientArchive.GetAllPatients());
                UpdateTopCounters();
                MessageBox.Show($"تمت إضافة المريض ({oldPatient.Name}) إلى طابور الانتظار.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void RefreshPatientGrid(List<Patient> patients)
        {
            dataGridView_Search_oldpatient.Rows.Clear();
            int index = 1;
            foreach (var p in patients)
            {
                dataGridView_Search_oldpatient.Rows.Add(index++, p.Name, p.NationalId, p.Status, p.Age);
            }
        }
        private void UpdateTopCounters()
        {
            int criticalCount = 0;
            foreach (var p in triageQueue.GetAllSorted())
            {
                if (p.Seriousness <= 2) criticalCount++;
            }
            label2.Text = criticalCount.ToString();

            int availableBeds = Math.Max(0, TotalBeds - triageQueue.TotalCount);
            label4.Text = availableBeds.ToString();
        }
        private void ClearInputs()
        {
            txt_patient_name.Clear();
            txt_patient_nationalnumber.Clear();
            txt_patient_age.Clear();
            combo_patient_bloodtype.SelectedIndex = -1;
            combo_patient_degree_of_seriousness.SelectedIndex = -1;
            lbl_Warning_field_empty1.Visible = false;
            lbl_Warning_field_empty2.Visible = false;
            lbl_Warning_field_empty3.Visible = false;
            lbl_Warning_field_empty4.Visible = false;
            lbl_Warning_field_empty5.Visible = false;
            txt_patient_name.Focus();
        }
        private void combo_patient_degree_of_seriousness_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbl_Warning_field_empty5.Visible = false;
        }
        private void bunifuThinButton24_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "خلي بالك لو في حاجة مهمة هتروح، عايز تخرج فعلاً؟",
                "تسجيل خروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void MoveNextOnEnter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (sender == txt_patient_name)
                {
                    txt_patient_nationalnumber.Focus();
                }
                else if (sender == txt_patient_nationalnumber)
                {
                    txt_patient_age.Focus();
                }
                else if (sender == txt_patient_age)
                {
                    combo_patient_bloodtype.Focus();
                    combo_patient_bloodtype.DroppedDown = true;
                }
                else if (sender == combo_patient_bloodtype)
                {
                    combo_patient_degree_of_seriousness.Focus();
                    combo_patient_degree_of_seriousness.DroppedDown = true;
                }
                else if (sender == combo_patient_degree_of_seriousness)
                {
                    btn_Add_to_waiting_queue1_Click(sender, EventArgs.Empty);
                    txt_patient_name.Focus();
                }
            }
        }
        private void bunifuThinButton21_Click(object sender, EventArgs e)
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
        private void AddIndexColumn(DataGridView grid)
        {
            grid.RowHeadersVisible = false;
            grid.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colIndex",
                HeaderText = "#",
                Width = 60,
                FillWeight = 30,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }
    }
}