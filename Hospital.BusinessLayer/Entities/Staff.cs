using System.Linq;
using System;
using System.Xml.Serialization;
using Hospital.BusinessLayer.Base;

namespace Hospital.BusinessLayer.Entities
{
    [XmlInclude(typeof(Doctor))]
    [XmlInclude(typeof(Nurse))]
    public abstract class Staff : BusinessObject
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FullName { get; set; }
        public string Department { get; set; }

        protected override void RegisterRules()
        {
            AddRule(new BusinessRule(nameof(FullName), "ФИО сотрудника не может быть пустым.",
                () => !string.IsNullOrWhiteSpace(FullName)));

            AddRule(new BusinessRule(nameof(Department), "Сотрудник должен быть привязан к отделению.",
                () => !string.IsNullOrWhiteSpace(Department)));
        }
    }
}
S
