using VetClinic.Domain.Models;

namespace VetClinic.Tests;

/// <summary>
/// Тестовые данные для unit-тестов, передаются в тесты через IClassFixture
/// </summary>
public class DataSid
{
    /// <summary>
    /// Специализации врачей
    /// </summary>
    public List<Specialization> Specializations { get; } =
    [
        new() { SpecializationId = 1,  SpecializationName = "Терапевт (собаки)", FocusSpecies = AnimalSpecies.Dog },
        new() { SpecializationId = 2,  SpecializationName = "Челюстно-лицевой хирург (общий)", FocusSpecies = null },
        new() { SpecializationId = 3,  SpecializationName = "Окулист (общий)", FocusSpecies = null },
        new() { SpecializationId = 4,  SpecializationName = "Дерматолог (рептилии)", FocusSpecies = AnimalSpecies.Reptile },
        new() { SpecializationId = 5,  SpecializationName = "Терапевт (птицы)", FocusSpecies = AnimalSpecies.Bird },
        new() { SpecializationId = 6,  SpecializationName = "Терапевт (общий)", FocusSpecies = null },
        new() { SpecializationId = 7,  SpecializationName = "Дерматолог (птицы)", FocusSpecies = AnimalSpecies.Bird },
        new() { SpecializationId = 8,  SpecializationName = "Терапевт (хомяки)", FocusSpecies = AnimalSpecies.Hamster },
        new() { SpecializationId = 9,  SpecializationName = "Хирург (кошки)", FocusSpecies = AnimalSpecies.Cat },
        new() { SpecializationId = 10, SpecializationName = "Хирург (собаки)", FocusSpecies = AnimalSpecies.Dog },
    ];

    /// <summary>
    /// Породы животных
    /// </summary>
    public List<Breed> Breeds { get; } =
    [
        new() { BreedId = 1,  BreedName = "Такса", Species = AnimalSpecies.Dog },
        new() { BreedId = 2,  BreedName = "Хаски", Species = AnimalSpecies.Dog },
        new() { BreedId = 3,  BreedName = "Мопс", Species = AnimalSpecies.Dog },
        new() { BreedId = 4,  BreedName = "Сфинкс", Species = AnimalSpecies.Cat },
        new() { BreedId = 5,  BreedName = "Сиамская", Species = AnimalSpecies.Cat },
        new() { BreedId = 6,  BreedName = "Попугай-неразлучник", Species = AnimalSpecies.Bird },
        new() { BreedId = 7,  BreedName = "Ворон", Species = AnimalSpecies.Bird },
        new() { BreedId = 8,  BreedName = "Карликовый", Species = AnimalSpecies.Rabbit },
        new() { BreedId = 9,  BreedName = "Игуана", Species = AnimalSpecies.Reptile },
        new() { BreedId = 10, BreedName = "Красноухая черепаха", Species = AnimalSpecies.Reptile },
        new() { BreedId = 11, BreedName = "Ара", Species = AnimalSpecies.Bird },
        new() { BreedId = 12, BreedName = "Какапо", Species = AnimalSpecies.Bird },
        new() { BreedId = 13, BreedName = "Сирийский", Species = AnimalSpecies.Hamster },
    ];

    public List<Owner> Owners { get; }
    public List<Pet> Pets { get; }
    public List<Veterinarian> Veterinarians { get; }
    public List<Appointment> Appointments { get; }

    public DataSid()
    {
        Owners =
        [
            new Owner
            {
                OwnerId = 1,
                OwnerFullName = "Щербаков Глеб Артёмович",
                OwnerAddress = "ул. Полярная, 47, кв. 12",
                OwnerPhone = "+79114470912"
            },
            new Owner
            {
                OwnerId = 2,
                OwnerFullName = "Аверина Ксения Романовна",
                OwnerAddress = "б-р Строителей, 3, кв. 88",
                OwnerPhone = "+79267710345"
            },
            new Owner
            {
                OwnerId = 3,
                OwnerFullName = "Дорохов Матвей Ильич",
                OwnerAddress = "ул. Космонавтов, 19, кв. 5",
                OwnerPhone = "+79035582147"
            },
            new Owner
            {
                OwnerId = 4,
                OwnerFullName = "Лаптева Вероника Павловна",
                OwnerAddress = "пер. Вишнёвый, 6, кв. 31",
                OwnerPhone = "+79882206473"
            },
            new Owner
            {
                OwnerId = 5,
                OwnerFullName = "Гаврилов Егор Станиславович",
                OwnerAddress = "ул. Заводская, 102, кв. 7",
                OwnerPhone = "+79653319820"
            },
            new Owner
            {
                OwnerId = 6,
                OwnerFullName = "Цветкова Алина Денисовна",
                OwnerAddress = "ул. Озёрная, 28, кв. 44",
                OwnerPhone = "+79994417658"
            },
            new Owner
            {
                OwnerId = 7,
                OwnerFullName = "Родионов Тимур Вячеславович",
                OwnerAddress = "пр. Металлургов, 55, кв. 19",
                OwnerPhone = "+79221176304"
            },
            new Owner
            {
                OwnerId = 8,
                OwnerFullName = "Панкратова Софья Игоревна",
                OwnerAddress = "ул. Солнечная, 14, кв. 3",
                OwnerPhone = "+79778854231"
            },
            new Owner
            {
                OwnerId = 9,
                OwnerFullName = "Юдин Арсений Максимович",
                OwnerAddress = "пер. Тихий, 9, кв. 26",
                OwnerPhone = "+79056629018"
            },
            new Owner
            {
                OwnerId = 10,
                OwnerFullName = "Нестерова Полина Валерьевна",
                OwnerAddress = "ул. Берёзовая, 71, кв. 60",
                OwnerPhone = "+79912240587"
            },
        ];

        Pets =
        [
            new Pet
            {
                PetId = 1,
                PetName = "Клякса",
                Species = AnimalSpecies.Cat,
                Breed = Breeds[3],
                PetBirthDate = new DateTime(2019, 11, 23),
                Weight = 4.7,
                Owner = Owners[0]
            },
            new Pet
            {
                PetId = 2,
                PetName = "Тайфун",
                Species = AnimalSpecies.Cat,
                Breed = Breeds[4],
                PetBirthDate = new DateTime(2015, 4, 2),
                Weight = 5.3,
                Owner = Owners[1]
            },
            new Pet
            {
                PetId = 3,
                PetName = "Гиена",
                Species = AnimalSpecies.Dog,
                Breed = Breeds[0],
                PetBirthDate = new DateTime(2016, 9, 17),
                Weight = 6.8,
                Owner = Owners[2]
            },
            new Pet
            {
                PetId = 4,
                PetName = "Шквал",
                Species = AnimalSpecies.Dog,
                Breed = Breeds[2],
                PetBirthDate = new DateTime(2020, 1, 30),
                Weight = 24.9,
                Owner = Owners[3]
            },
            new Pet
            {
                PetId = 5,
                PetName = "Пуфик",
                Species = AnimalSpecies.Rabbit,
                Breed = Breeds[7],
                PetBirthDate = new DateTime(2022, 6, 8),
                Weight = 1.7,
                Owner = Owners[4]
            },
            new Pet
            {
                PetId = 6,
                PetName = "Семён",
                Species = AnimalSpecies.Bird,
                Breed = Breeds[5],
                PetBirthDate = new DateTime(2020, 12, 1),
                Weight = 0.04,
                Owner = Owners[5]
            },
            new Pet
            {
                PetId = 7,
                PetName = "Шустрик",
                Species = AnimalSpecies.Hamster,
                Breed = Breeds[12],
                PetBirthDate = new DateTime(2023, 2, 19),
                Weight = 0.16,
                Owner = Owners[6]
            },
            new Pet
            {
                PetId = 8,
                PetName = "Лапка",
                Species = AnimalSpecies.Rabbit,
                Breed = Breeds[7],
                PetBirthDate = new DateTime(2021, 10, 4),
                Weight = 1.2,
                Owner = Owners[7]
            },
            new Pet
            {
                PetId = 9,
                PetName = "Цыган",
                Species = AnimalSpecies.Dog,
                Breed = Breeds[1],
                PetBirthDate = new DateTime(2018, 7, 27),
                Weight = 9.4,
                Owner = Owners[0]
            },
            new Pet
            {
                PetId = 10,
                PetName = "Цезарь",
                Species = AnimalSpecies.Reptile,
                Breed = Breeds[9],
                PetBirthDate = new DateTime(2014, 3, 15),
                Weight = 27.3,
                Owner = Owners[2]
            },
            new Pet
            {
                PetId = 11,
                PetName = "Рокки",
                Species = AnimalSpecies.Dog,
                Breed = Breeds[1],
                PetBirthDate = new DateTime(2019, 8, 11),
                Weight = 10.6,
                Owner = Owners[1]
            },
        ];

        Owners[0].Pets.AddRange([Pets[0], Pets[8]]);
        Owners[1].Pets.AddRange([Pets[1], Pets[10]]);
        Owners[2].Pets.AddRange([Pets[2], Pets[9]]);
        Owners[3].Pets.Add(Pets[3]);
        Owners[4].Pets.Add(Pets[4]);
        Owners[5].Pets.Add(Pets[5]);
        Owners[6].Pets.Add(Pets[6]);
        Owners[7].Pets.Add(Pets[7]);

        Veterinarians =
        [
            new Veterinarian
            {
                VeterinarianId = 1,
                VeterinarianPassportNumber = "6714 830259",
                VeterinarianFullName = "Богданов Роман Игнатьевич",
                VeterinarianBirthYear = 1984,
                Specialization = Specializations[0],
                WorkExperienceYears = 14
            },
            new Veterinarian
            {
                VeterinarianId = 2,
                VeterinarianPassportNumber = "4509 117648",
                VeterinarianFullName = "Королёв Денис Артурович",
                VeterinarianBirthYear = 1979,
                Specialization = Specializations[1],
                WorkExperienceYears = 19
            },
            new Veterinarian
            {
                VeterinarianId = 3,
                VeterinarianPassportNumber = "8023 504971",
                VeterinarianFullName = "Мельникова Вера Олеговна",
                VeterinarianBirthYear = 1987,
                Specialization = Specializations[2],
                WorkExperienceYears = 10
            },
            new Veterinarian
            {
                VeterinarianId = 4,
                VeterinarianPassportNumber = "2916 733402",
                VeterinarianFullName = "Зуев Константин Львович",
                VeterinarianBirthYear = 1982,
                Specialization = Specializations[3],
                WorkExperienceYears = 13
            },
            new Veterinarian
            {
                VeterinarianId = 5,
                VeterinarianPassportNumber = "5140 268195",
                VeterinarianFullName = "Афанасьев Илья Валерьевич",
                VeterinarianBirthYear = 1990,
                Specialization = Specializations[4],
                WorkExperienceYears = 8
            },
            new Veterinarian
            {
                VeterinarianId = 6,
                VeterinarianPassportNumber = "7305 481026",
                VeterinarianFullName = "Соловьёва Марина Игоревна",
                VeterinarianBirthYear = 1981,
                Specialization = Specializations[5],
                WorkExperienceYears = 17
            },
            new Veterinarian
            {
                VeterinarianId = 7,
                VeterinarianPassportNumber = "3618 902753",
                VeterinarianFullName = "Ефимов Артём Дмитриевич",
                VeterinarianBirthYear = 1986,
                Specialization = Specializations[6],
                WorkExperienceYears = 11
            },
            new Veterinarian
            {
                VeterinarianId = 8,
                VeterinarianPassportNumber = "6251 309874",
                VeterinarianFullName = "Трофимов Никита Юрьевич",
                VeterinarianBirthYear = 1992,
                Specialization = Specializations[7],
                WorkExperienceYears = 6
            },
            new Veterinarian
            {
                VeterinarianId = 9,
                VeterinarianPassportNumber = "1874 650329",
                VeterinarianFullName = "Киселёва Ольга Андреевна",
                VeterinarianBirthYear = 1983,
                Specialization = Specializations[8],
                WorkExperienceYears = 14
            },
            new Veterinarian
            {
                VeterinarianId = 10,
                VeterinarianPassportNumber = "9460 217536",
                VeterinarianFullName = "Прохоров Вадим Фёдорович",
                VeterinarianBirthYear = 1971,
                Specialization = Specializations[9],
                WorkExperienceYears = 29
            },
        ];

        Appointments =
        [
            new Appointment
            {
                AppointmentId = 1,
                AppointmentDateTime = new DateTime(2026, 6, 3, 10, 0, 0),
                OfficeNumber = "12",
                IsRepeat = true,
                Pet = Pets[2],
                Veterinarian = Veterinarians[0]
            },
            new Appointment
            {
                AppointmentId = 2,
                AppointmentDateTime = new DateTime(2026, 6, 5, 11, 30, 0),
                OfficeNumber = "12",
                IsRepeat = true,
                Pet = Pets[3],
                Veterinarian = Veterinarians[0]
            },
            new Appointment
            {
                AppointmentId = 3,
                AppointmentDateTime = new DateTime(2026, 6, 10, 9, 0, 0),
                OfficeNumber = "12",
                IsRepeat = true,
                Pet = Pets[9],
                Veterinarian = Veterinarians[5]
            },
            new Appointment
            {
                AppointmentId = 4,
                AppointmentDateTime = new DateTime(2026, 6, 12, 14, 0, 0),
                OfficeNumber = "7",
                IsRepeat = false,
                Pet = Pets[0],
                Veterinarian = Veterinarians[1]
            },
            new Appointment
            {
                AppointmentId = 5,
                AppointmentDateTime = new DateTime(2026, 6, 18, 16, 30, 0),
                OfficeNumber = "7",
                IsRepeat = true,
                Pet = Pets[1],
                Veterinarian = Veterinarians[6]
            },
            new Appointment
            {
                AppointmentId = 6,
                AppointmentDateTime = new DateTime(2026, 6, 20, 10, 0, 0),
                OfficeNumber = "3",
                IsRepeat = false,
                Pet = Pets[5],
                Veterinarian = Veterinarians[2]
            },
            new Appointment
            {
                AppointmentId = 7,
                AppointmentDateTime = new DateTime(2026, 6, 25, 13, 0, 0),
                OfficeNumber = "3",
                IsRepeat = true,
                Pet = Pets[9],
                Veterinarian = Veterinarians[3]
            },

            new Appointment
            {
                AppointmentId = 8,
                AppointmentDateTime = new DateTime(2025, 5, 14, 9, 0, 0),
                OfficeNumber = "12",
                IsRepeat = true,
                Pet = Pets[2],
                Veterinarian = Veterinarians[0]
            },
            new Appointment
            {
                AppointmentId = 9,
                AppointmentDateTime = new DateTime(2025, 5, 20, 11, 0, 0),
                OfficeNumber = "12",
                IsRepeat = false,
                Pet = Pets[3],
                Veterinarian = Veterinarians[5]
            },

            new Appointment
            {
                AppointmentId = 10,
                AppointmentDateTime = new DateTime(2024, 4, 5, 10, 0, 0),
                OfficeNumber = "7",
                IsRepeat = false,
                Pet = Pets[2],
                Veterinarian = Veterinarians[0]
            },
            new Appointment
            {
                AppointmentId = 11,
                AppointmentDateTime = new DateTime(2024, 4, 7, 15, 0, 0),
                OfficeNumber = "7",
                IsRepeat = false,
                Pet = Pets[9],
                Veterinarian = Veterinarians[5]
            },

            new Appointment
            {
                AppointmentId = 12,
                AppointmentDateTime = new DateTime(2023, 3, 1, 9, 30, 0),
                OfficeNumber = "12",
                IsRepeat = false,
                Pet = Pets[8],
                Veterinarian = Veterinarians[0]
            },

            new Appointment
            {
                AppointmentId = 13,
                AppointmentDateTime = new DateTime(2023, 6, 7, 14, 0, 0),
                OfficeNumber = "12",
                IsRepeat = false,
                Pet = Pets[10],
                Veterinarian = Veterinarians[0]

            },
                        new Appointment
            {
                AppointmentId = 14,
                AppointmentDateTime = new DateTime(2023, 6, 22, 10, 0, 0),
                OfficeNumber = "15",
                IsRepeat = true,
                Pet = Pets[6],
                Veterinarian = Veterinarians[7]
            },
            new Appointment
            {
                AppointmentId = 15,
                AppointmentDateTime = new DateTime(2023, 6, 28, 11, 0, 0),
                OfficeNumber = "15",
                IsRepeat = false,
                Pet = Pets[10],
                Veterinarian = Veterinarians[3]
            },
        ];
    }
}