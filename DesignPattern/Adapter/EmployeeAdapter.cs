// In case you need some guidance: https://refactoring.guru/design-patterns/adapter
namespace DesignPattern.Adapter
{
    public class EmployeeAdapter : ITarget
    {
        private readonly BillingSystem thirdPartyBillingSystem = new();

        public void ProcessCompanySalary(string[,] employeeArray)
        {
            var employees = new List<Employee>();
            for(int i = 0; i < employeeArray.GetLength(0); i++)
            {
                employees.Add(new Employee(
                    int.Parse(employeeArray[i, 0]),
                    employeeArray[i, 1],
                    employeeArray[i, 2],
                    decimal.Parse(employeeArray[i, 3])
                    )
                );
            }

            thirdPartyBillingSystem.ProcessSalary(employees);
        }
    }
}
