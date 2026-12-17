using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Hospital.BusinessLayer.Entities;
using Hospital.BusinessLayer.Entities.Prescriptions;
using Hospital.ServiceLayer;

namespace Hospital.PresentationLayer
{
    public class MainForm : Form
    {
        private readonly IHospitalService _service = new HospitalService();

        // Элементы управления
        private TextBox txtPatientName, txtDiagnosis, txtPrescriptionDesc, txtMedName, txtDosage;
        private DateTimePicker dtpBirthDate;
        private ComboBox cmbDepartment, cmbPatients, cmbPrescriptionType, cmbStaff;
        private NumericUpDown numCount;
        private ListBox lstPrescriptions;
        private TextBox txtEpicrisis;

        public MainForm()
        {
            Text = "Система управления больницей (Многоуровневая архитектура)";
            Size = new Size(850, 620);
            StartPosition = FormStartPosition.CenterScreen;

            SeedInitialStaff();
            InitializeControls();
            RefreshPatientsList();
        }

        // Начальное заполнение персонала при первом запуске
        private void SeedInitialStaff()
        {
            if (_service.GetAllStaff().Count > 0) return;

            _service.RegisterStaff(new Doctor { FullName = "Ковалев Д.С. (Кардиолог)", Department = "Кардиология", Specialization = "Кардиолог", IsOnDuty = true });
            _service.RegisterStaff(new Nurse { FullName = "Морозова Е.В. (Медсестра)", Department = "Кардиология", Category = "Процедурная" });
            _service.RegisterStaff(new Doctor { FullName = "Соколов А.П. (Хирург)", Department = "Хирургия", Specialization = "Хирург", IsOnDuty = true });
            _service.RegisterStaff(new Nurse { FullName = "Волкова И.Н. (Медсестра)", Department = "Хирургия", Category = "Палатная" });
        }

        private void InitializeControls()
        {
            // --- Блок 1: Прием пациента ---
            var grpAdmit = new GroupBox { Text = "1. Госпитализация пациента", Location = new Point(12, 12), Size = new Size(390, 210) };

            grpAdmit.Controls.Add(new Label { Text = "ФИО пациента:", Location = new Point(10, 25), AutoSize = true });
            txtPatientName = new TextBox { Location = new Point(130, 22), Width = 240 };

            grpAdmit.Controls.Add(new Label { Text = "Дата рождения:", Location = new Point(10, 55), AutoSize = true });
            dtpBirthDate = new DateTimePicker { Location = new Point(130, 52), Width = 240, Format = DateTimePickerFormat.Short, Value = new DateTime(1985, 1, 1) };

            grpAdmit.Controls.Add(new Label { Text = "Отделение:", Location = new Point(10, 85), AutoSize = true });
            cmbDepartment = new ComboBox { Location = new Point(130, 82), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDepartment.Items.AddRange(new object[] { "Кардиология", "Хирургия" });
            cmbDepartment.SelectedIndex = 0;

            grpAdmit.Controls.Add(new Label { Text = "Диагноз:", Location = new Point(10, 115), AutoSize = true });
            txtDiagnosis = new TextBox { Location = new Point(130, 112), Width = 240 };

            var btnAdmit = new Button { Text = "Оформить поступление", Location = new Point(130, 150), Width = 240, Height = 35 };
            btnAdmit.Click += BtnAdmit_Click;

            grpAdmit.Controls.AddRange(new Control[] { txtPatientName, dtpBirthDate, cmbDepartment, txtDiagnosis, btnAdmit });

            // --- Блок 2: Назначения врача ---
            var grpPresc = new GroupBox { Text = "2. Назначения и лечение", Location = new Point(415, 12), Size = new Size(405, 250) };

            grpPresc.Controls.Add(new Label { Text = "Пациент:", Location = new Point(10, 25), AutoSize = true });
            cmbPatients = new ComboBox { Location = new Point(130, 22), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPatients.SelectedIndexChanged += (s, e) => RefreshPatientDetails();

            grpPresc.Controls.Add(new Label { Text = "Тип назначения:", Location = new Point(10, 55), AutoSize = true });
            cmbPrescriptionType = new ComboBox { Location = new Point(130, 52), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPrescriptionType.Items.AddRange(new object[] { "Медикаментозное (Инъекции)", "Медикаментозное (Таблетки)", "Диагностическое (УЗИ/Анализы)", "Профилактическое (Массаж/ЛФК)" });
            cmbPrescriptionType.SelectedIndex = 0;

            grpPresc.Controls.Add(new Label { Text = "Описание:", Location = new Point(10, 85), AutoSize = true });
            txtPrescriptionDesc = new TextBox { Location = new Point(130, 82), Width = 260 };

            grpPresc.Controls.Add(new Label { Text = "Препарат / Вид:", Location = new Point(10, 115), AutoSize = true });
            txtMedName = new TextBox { Location = new Point(130, 112), Width = 260 };

            grpPresc.Controls.Add(new Label { Text = "Дозировка / Кол-во:", Location = new Point(10, 145), AutoSize = true });
            txtDosage = new TextBox { Location = new Point(130, 142), Width = 160, Text = "1 таб. 2 раза/день" };
            numCount = new NumericUpDown { Location = new Point(300, 142), Width = 90, Minimum = 1, Maximum = 30, Value = 5 };

            var btnAddPresc = new Button { Text = "Добавить назначение в ЭМК", Location = new Point(130, 180), Width = 260, Height = 35 };
            btnAddPresc.Click += BtnAddPresc_Click;

            grpPresc.Controls.AddRange(new Control[] { cmbPatients, cmbPrescriptionType, txtPrescriptionDesc, txtMedName, txtDosage, numCount, btnAddPresc });

            // --- Блок 3: Выполнение и Эпикриз ---
            var grpExec = new GroupBox { Text = "3. ЭМК пациента, выполнение и выписка", Location = new Point(12, 270), Size = new Size(808, 295) };

            lstPrescriptions = new ListBox { Location = new Point(10, 25), Size = new Size(380, 180) };

            grpExec.Controls.Add(new Label { Text = "Исполнитель:", Location = new Point(10, 215), AutoSize = true });
            cmbStaff = new ComboBox { Location = new Point(95, 212), Width = 295, DropDownStyle = ComboBoxStyle.DropDownList };

            var btnComplete = new Button { Text = "Отметить выполненным", Location = new Point(10, 245), Width = 185, Height = 35 };
            btnComplete.Click += BtnComplete_Click;

            var btnDischarge = new Button { Text = "Выписать (Эпикриз)", Location = new Point(205, 245), Width = 185, Height = 35 };
            btnDischarge.Click += BtnDischarge_Click;

            txtEpicrisis = new TextBox { Location = new Point(405, 25), Size = new Size(390, 255), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 9) };

            grpExec.Controls.AddRange(new Control[] { lstPrescriptions, cmbStaff, btnComplete, btnDischarge, txtEpicrisis });

            Controls.AddRange(new Control[] { grpAdmit, grpPresc, grpExec });
        }

        private void BtnAdmit_Click(object sender, EventArgs e)
        {
            try
            {
                var dept = cmbDepartment.SelectedItem.ToString();
                var patient = new Patient { FullName = txtPatientName.Text, BirthDate = dtpBirthDate.Value };
                _service.AdmitPatient(patient, txtDiagnosis.Text, dept);

                var doctor = _service.GetDoctorsByDepartment(dept).FirstOrDefault();
                if (doctor != null) _service.AssignDoctor(patient.Id, doctor.Id);

                txtPatientName.Clear();
                txtDiagnosis.Clear();
                RefreshPatientsList();
                MessageBox.Show("Пациент успешно госпитализирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAddPresc_Click(object sender, EventArgs e)
        {
            if (!(cmbPatients.SelectedItem is ComboItem selectedPatient)) return;
            try
            {
                var patient = _service.GetActivePatients().First(p => p.Id == selectedPatient.Id);
                var doctorId = patient.AttendingDoctorId ?? Guid.NewGuid();
                Prescription presc;

                switch (cmbPrescriptionType.SelectedIndex)
                {
                    case 0:
                        presc = new MedicationPrescription { PrescribedByDoctorId = doctorId, Description = txtPrescriptionDesc.Text, IsInjection = true, MedicationName = txtMedName.Text, QuantityOrDays = (int)numCount.Value };
                        break;
                    case 1:
                        presc = new MedicationPrescription { PrescribedByDoctorId = doctorId, Description = txtPrescriptionDesc.Text, IsInjection = false, MedicationName = txtMedName.Text, Dosage = txtDosage.Text, QuantityOrDays = (int)numCount.Value };
                        break;
                    case 2:
                        presc = new DiagnosticPrescription { PrescribedByDoctorId = doctorId, Description = txtPrescriptionDesc.Text, ExaminationType = txtMedName.Text };
                        break;
                    default:
                        presc = new PreventivePrescription { PrescribedByDoctorId = doctorId, Description = txtPrescriptionDesc.Text, ProcedureName = txtMedName.Text, SessionsCount = (int)numCount.Value };
                        break;
                }

                _service.AddPrescription(patient.Id, presc);
                txtPrescriptionDesc.Clear();
                txtMedName.Clear();
                RefreshPatientDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnComplete_Click(object sender, EventArgs e)
