using System;
using System.Reflection;

class Program
{
    static void Main()
    {
        // Step 1: Get Type of Employee class
        Type empType = typeof(Employee);

        Console.WriteLine("Class Name: " + empType.Name);

        // Step 2: Display all Methods
        Console.WriteLine("\nMethods in Employee class:");
        MethodInfo[] methods = empType.GetMethods();

        foreach (MethodInfo method in methods)
        {
            Console.WriteLine(method.Name);
        }

        // Step 3: Create object using Reflection
        object empObj = Activator.CreateInstance(empType);

        // Step 4: Set Property Values using Reflection
        PropertyInfo propId = empType.GetProperty("Id");
        PropertyInfo propName = empType.GetProperty("Name");

        propId.SetValue(empObj, 101);
        propName.SetValue(empObj, "Haritha");

        // Step 5: Invoke Display Method
        MethodInfo displayMethod = empType.GetMethod("Display");
        displayMethod.Invoke(empObj, null);

        // Step 6: Invoke Work Method
        MethodInfo workMethod = empType.GetMethod("Work");
        workMethod.Invoke(empObj, null);
    }
}
