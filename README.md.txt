# Информационная система «Больница» (HospitalSystem)

Учебный проект по проектированию многоуровневой архитектуры программного обеспечения на C# (.NET / Windows Forms).

## Архитектура проекта

Решение разделено на 4 независимых слоя:

1. **Hospital.BusinessLayer** — бизнес-сущности (`Patient`, `Doctor`, `Nurse`, `MedicalRecord`, иерархия `Prescription`) и механизм валидации (`BusinessObject`, `BusinessRule`).
2. **Hospital.DataAccessLayer** — слой доступа к данным, реализованный по паттерну **DAO** (`IPatientDao`, `IStaffDao`, `IMedicalRecordDao`) с полиморфной XML-сериализацией.
3. **Hospital.ServiceLayer** — слой сервисов (`HospitalService`), реализующий паттерны **Façade** и **Repository**, а также бизнес-правила разграничения прав персонала.
4. **Hospital.PresentationLayer** — графический интерфейс пользователя на Windows Forms, взаимодействующий исключительно с `IHospitalService`.

## Запуск проекта

1. Откройте файл `HospitalSystem.sln` в Visual Studio.
2. Назначьте проект `Hospital.PresentationLayer` запускаемым (*Set as Startup Project*).
3. Нажмите `F5` для сборки и запуска приложения.

