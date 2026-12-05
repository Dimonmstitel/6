using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Hospital.BusinessLayer.Entities;
using Hospital.BusinessLayer.Entities.Prescriptions;
using Hospital.ServiceLayer;

namespace Hospital.Tests
{
    [TestClass]
    public class HospitalServiceTests
    {
        private IHospitalService _service;

        // Очищаем тестовые XML-файлы перед каждым тестом для чистоты проверки
        [TestInitialize]
        public void Setup()
        {
            if (File.Exists("patients.xml")) File.Delete("patients.xml");
            if (File.Exists("staff.xml")) File.Delete("staff.xml");
            if (File.Exists("medical_records.xml")) File.Delete("medical_records.xml");

            _service = new HospitalService();
        }

        [TestMethod]
        public void Patient_Validation_ShouldFail_WhenNameIsEmptyOrDateInFuture()
        {
            // Arrange
            var invalidPatient = new Patient
            {
                FullName = "",
                BirthDate = DateTime.Now.AddDays(10),
                Department = "Кардиология"
            };

            // Act
            bool isValid = invalidPatient.IsValid();

            // Assert
            Assert.IsFalse(isValid, "Пациент с пустым ФИО и датой в будущем не должен проходить валидацию.");
            Assert.AreEqual(2, invalidPatient.Errors.Count);
        }

        [TestMethod]
        public void AdmitPatient_ShouldCreatePatientAndMedicalRecord()
        {
            // Arrange
            var patient = new Patient
            {
                FullName = "Иванов Иван Иванович",
                BirthDate = new DateTime(1990, 5, 15)
            };

            // Act
            _service.AdmitPatient(patient, "Острый гастрит", "Терапия");
            var activePatients = _service.GetActivePatients();
            var record = _service.GetPatientRecord(patient.Id);

            // Assert
            Assert.AreEqual(1, activePatients.Count);
            Assert.IsNotNull(record, "При госпитализации должна создаваться ЭМК.");
            Assert.AreEqual("Острый гастрит", record.InitialDiagnosis);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CompletePrescription_ShouldThrow_WhenDoctorTriesToGiveInjection()
        {
            // Arrange
            var doctor = new Doctor { FullName = "Петров А.В.", Department = "Хирургия", Specialization = "Хирург" };
            var patient = new Patient { FullName = "Сидоров К.П.", BirthDate = new DateTime(1985, 3, 10) };

            _service.RegisterStaff(doctor);
            _service.AdmitPatient(patient, "Аппендицит", "Хирургия");

            var injection = new MedicationPrescription
            {
                PrescribedByDoctorId = doctor.Id,
                Description = "Обезболивающий укол",
                IsInjection = true,
                MedicationName = "Кеторол",
                QuantityOrDays = 2
            };
            _service.AddPrescription(patient.Id, injection);

            // Act — врач пытается сам выполнить медикаментозное назначение (ожидаем исключение)
            _service.CompletePrescription(patient.Id, injection.Id, doctor.Id);
        }

        [TestMethod]
        public void FullTreatmentCycle_ShouldGenerateValidEpicrisis()
        {
            // Arrange
            var doctor = new Doctor { FullName = "Смирнов В.О.", Department = "Кардиология", Specialization = "Кардиолог" };
            var nurse = new Nurse { FullName = "Кузнецова М.И.", Department = "Кардиология", Category = "Процедурная" };
            var patient = new Patient { FullName = "Николаев Д.А.", BirthDate = new DateTime(1975, 11, 2) };

            _service.RegisterStaff(doctor);
            _service.RegisterStaff(nurse);
            _service.AdmitPatient(patient, "Ишемическая болезнь сердца", "Кардиология");

            var med = new MedicationPrescription
            {
                PrescribedByDoctorId = doctor.Id,
                Description = "Прием аспирина",
                IsInjection = false,
                MedicationName = "Аспирин Кардио",
                Dosage = "100 мг",
                QuantityOrDays = 10
            };
            var diag = new DiagnosticPrescription
            {
                PrescribedByDoctorId = doctor.Id,
                Description = "Суточный мониторинг ЭКГ",
                ExaminationType = "Холтер"
            };

            _service.AddPrescription(patient.Id, med);
            _service.AddPrescription(patient.Id, diag);

            // Act — медсестра дает таблетки, врач проводит диагностику, затем выписка
            _service.CompletePrescription(patient.Id, med.Id, nurse.Id);
            _service.CompletePrescription(patient.Id, diag.Id, doctor.Id);
            string epicrisis = _service.DischargePatientAndGetEpicrisis(patient.Id);

            // Assert
            Assert.AreEqual(0, _service.GetActivePatients().Count, "После выписки пациент не должен числиться активным.");
            Assert.IsTrue(epicrisis.Contains("Николаев Д.А."));
            Assert.IsTrue(epicrisis.Contains("Прием аспирина"));
            Assert.IsTrue(epicrisis.Contains("Суточный мониторинг ЭКГ"));
        }
    }
}
