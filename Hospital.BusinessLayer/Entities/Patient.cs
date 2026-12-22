using System.Linq;
using System;
using Hospital.BusinessLayer.Base;

namespace Hospital.BusinessLayer.Entities
{
    public class Patient : BusinessObject
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Department { get; set; }
        public Guid? AttendingDoctorId { get; set; }
        public bool IsDischarged { get; set; }

        protected override void RegisterRules()
        {
            AddRule(new BusinessRule(nameof(FullName), "ФИО пациента не может быть пустым.",
                () => !string.IsNullOrWhiteSpace(FullName)));

            AddRule(new BusinessRule(nameof(BirthDate), "Указана некорректная дата рождения пациента.",
                () => BirthDate <= DateTime.Now && BirthDate >= new DateTime(1900, 1, 1)));

            AddRule(new BusinessRule(nameof(Department), "Не указано отделение для госпитализации.",
                () => !string.IsNullOrWhiteSpace(Department)));
            AddRule(new BusinessRule(nameof(FullName),
    "ФИО не должно содержать цифры.",
    () => string.IsNullOrWhiteSpace(FullName) || !FullName.Any(char.IsDigit)
));

        }
    }
}
