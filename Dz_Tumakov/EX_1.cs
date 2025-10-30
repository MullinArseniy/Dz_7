using Dz_Latypova_TaskGroup;
using System.Collections.Generic;

class Employee
{
    public string Name { get; }
    public List<Employee> Managers { get; }
    public string Department { get; }

    public Employee(string name, string department, params Employee[] managers)
    {
        Name = name;
        Department = department;
        Managers = new List<Employee>(managers);
    }

    // Проверка может ли сотрудник принять задачу от начальника assigner
    public bool CanAcceptTaskFrom(Employee assigner)
    {
        return Managers.Contains(assigner);
    }

    public override string ToString()
    {
        return Name;
    }
}

class Task
{
    public string Title { get; }
    public TaskGroup Group { get; }

    public Task(string title, TaskGroup group)
    {
        Title = title;
        Group = group;
    }
}

class Program
{
    static void AssignTask(Employee assigner, Employee assignee, Task task)
    {
        Console.WriteLine($"От {assigner.Name} даётся задача «{task.Title}» {assignee.Name}");

        // Проверяем соответствует ли задача группе сотрудника
        bool correctGroup = (task.Group == TaskGroup.Managers &&
                             (assignee == assigner || assignee.Managers.Contains(assigner)) ||
                             (task.Group == TaskGroup.SystemAdmins && assignee.Department.Contains("cистемщик")) ||
                             (task.Group == TaskGroup.Developers && assignee.Department.Contains("разработчик")));

        if (!correctGroup)
        {
            Console.WriteLine("Но задача не подходит по группе сотрудников. Отказ.");
            return;
        }

        // Проверяем, что назначающий - прямой руководитель
        if (assignee.CanAcceptTaskFrom(assigner))
        {
            Console.WriteLine("Берёт задачу.");
        }
        else
        {
            Console.WriteLine("Отказывается брать задачу — не прямой руководитель.");
        }
    }
   
    
    static void Main()
    {
        // Создаём иерархию сотрудников

        Employee timur = new Employee("Тимур", "Генеральный директор");

        Employee rashid = new Employee("Рашид", "Финансовый директор", timur);
        Employee ilham = new Employee("О Ильхам", "Директор по автоматизации", timur);

        Employee lukas = new Employee("Лукас", "Бухгалтерия", rashid);

        Employee orkadiy = new Employee("Оркадий", "Начальник ИТ отдела", ilham);
        Employee volodya = new Employee("Володя", "Зам. начальника ИТ отдела", orkadiy);

        // Системщики
        Employee ilshat = new Employee("Ильшат", "Начальник сектор системщиков", orkadiy, volodya);
        Employee ivanych = new Employee("Иваныч", "Зам. начальника сектор системщиков", ilshat);
        Employee ilya = new Employee("Илья", "Системщик", ivanych);
        Employee vitya = new Employee("Витя", "Системщик", ivanych);
        Employee zhenya = new Employee("Женя", "Системщик", ivanych);

        // Разработчики
        Employee sergey = new Employee("Сергей", "Начальник сектор разработчиков", orkadiy, volodya);
        Employee laysan = new Employee("Ляйсан", "Зам. начальника сектор разработчиков", sergey);
        Employee marat = new Employee("Марат", "Разработчик", laysan);
        Employee dina = new Employee("Дина", "Разработчик", laysan);
        Employee ildar = new Employee("Ильдар", "Разработчик", laysan);
        Employee anton = new Employee("Антон", "Разработчик", laysan);

        // Задачи для групп
        Task task1 = new Task("Настроить сеть", TaskGroup.SystemAdmins);
        Task task2 = new Task("Разработка модуля", TaskGroup.Developers);
        Task task3 = new Task("Отчет для начальства", TaskGroup.Managers);

        // Попытка назначить задачи
        AssignTask(orkadiy, ilya, task1);
        AssignTask(laysan, dina, task2);
        AssignTask(rashid, lukas, task3);
        AssignTask(sergey, laysan, task2); 
        AssignTask(volodya, ilshat, task1);

    }
}


    
