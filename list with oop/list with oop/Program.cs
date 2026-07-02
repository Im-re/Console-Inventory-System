using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;


public class Item
{
    public string Name { get; set; } 
    public int Price { get; set; }
    public bool IsAvailable { get; set; }

}

public class ProcessManager
{
    private List<Item> myList = new List<Item>();
    private string filePath = "storage1.json";


    public void LoadData()
    {

        if (File.Exists(filePath))
        {

            string jsonText = File.ReadAllText(filePath);


            if (!string.IsNullOrWhiteSpace(jsonText))
            {

                myList = JsonSerializer.Deserialize<List<Item>>(jsonText);
            }

            Console.WriteLine("Data loaded successfully from JSON!");
        }
        else
        {
            Console.WriteLine("File not found pls create one and change filepath in the code.");
        }
            
        
    }

    // YENİ: Listeyi dosyaya geri yazma metodu (SEN DOLDURACAKSIN)
    public void SaveData()
    {
        string jsonText = JsonSerializer.Serialize(myList);
        File.WriteAllText(filePath, jsonText);

        
    }

    public void AddItem()
    {
        Console.WriteLine("\nEnter the item name:");
        string name = Console.ReadLine() ?? "";

        Console.WriteLine("Enter the Price value:");
        string priceInput = Console.ReadLine() ?? "";

        if (int.TryParse(priceInput, out int priceValue))
        {
            Console.WriteLine("Is your item available? (yes/no):");
            string availability = Console.ReadLine()?.ToLower() ?? "";

            bool isAvailable = (availability == "yes");

            if (availability == "yes" || availability == "no")
            {
                Item newItem = new Item
                {
                    Name = name,
                    Price = priceValue,
                    IsAvailable = isAvailable
                };

                myList.Add(newItem);
                Console.WriteLine($"{name} added to the list!"); 

                SaveData();
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter 'yes' or 'no'.");
            }
        }
        else
        {
            Console.WriteLine("Invalid price value. Please enter a valid integer.");
        }
    }

    public void ReadList()
    {
        Console.WriteLine("\n--- Items in the List ---");
        if (myList.Count == 0) Console.WriteLine("List is empty.");

        foreach (var item in myList)
        {
            Console.WriteLine($"Item Name: {item.Name}, Price: {item.Price}, Available: {item.IsAvailable}");
        }
        Console.WriteLine("-------------------------");
    }

    public void ItemDelete()
    {
        if (myList.Count <= 0)
        {
            Console.WriteLine("List is empty. No items to delete.");
            return;
        }
        if (myList.Count > 0)
        {
            Console.WriteLine("Select the item NUMBER you want to delete:");
            for (int i = 0; i < myList.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {myList[i].Name}");
            }
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int numero))
            {
                if (numero > 0 && numero <= myList.Count)
                {
                    myList.Remove(myList[numero - 1]);
                    Console.WriteLine($"{numero} deleted successfully!");
                    SaveData();
                }
                else
                {
                    Console.WriteLine("Invalid item number.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                return;
            }
        }
    


    }
    
    public void EditItem()
    {
        Console.Write("Select an item to edit:");
        Console.WriteLine("Select the item NUMBER to edit:");
        if (myList.Count == 0)
        {
            Console.WriteLine("List is empty. No items to edit.");
            return;
        }

        for (int i = 0; i < myList.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {myList[i].Name} (Current Price: {myList[i].Price})");
        }
        string ItemSelectInput = Console.ReadLine() ?? "";
        if (int.TryParse(ItemSelectInput, out int numero))
        {
            if (numero > myList.Count || numero <= 0)
            {
                Console.WriteLine("Invalid item number.");
                return;
            }
            
            Item itemToEdit = myList[numero - 1];
            while (true)
            {
                Console.WriteLine($"Editing item: {itemToEdit.Name} (Current Price: {itemToEdit.Price}) (Is Available: {itemToEdit.IsAvailable})");
                Console.WriteLine("For editting Name press 1 , Price press 2, Availability press 3 or 4 to cancel:");
                string editChoice = Console.ReadLine() ?? "";
                if (int.TryParse(editChoice, out int editChoiceValue))
                {
                    if (editChoiceValue == 1)
                    {
                        Console.WriteLine($"Editting {itemToEdit.Name}:");
                        string newName = Console.ReadLine() ?? "";
                        Console.WriteLine($"{itemToEdit.Name} was changed to {newName}");
                        itemToEdit.Name = newName;
                        SaveData();
                    }
                    else if (editChoiceValue == 2)
                    {
                        Console.WriteLine($"Editting {itemToEdit.Name}'s {itemToEdit.Price}:");
                        string newPriceInput = Console.ReadLine() ?? "";
                        if (int.TryParse(newPriceInput, out int newPrice))
                        {
                            Console.WriteLine($"{itemToEdit.Price} was changed to {newPrice}");
                            itemToEdit.Price = newPrice;
                            SaveData();

                        }
                        else
                        {
                            Console.WriteLine("Invalid price value. Please enter a valid integer.");
                        }
                    }
                    else if (editChoiceValue == 3)
                    {
                        Console.WriteLine($"Editting {itemToEdit.Name}'s availability:");
                        Console.Write("Is it available? (yes/no): ");
                        string newAvailableInput = Console.ReadLine()?.ToLower() ?? "";
                        if (newAvailableInput == "yes")
                        {
                            bool newAvailability = (newAvailableInput == "yes");
                            Console.WriteLine($"{itemToEdit.IsAvailable} was changed to {newAvailability}");
                            itemToEdit.IsAvailable = newAvailability;
                            SaveData();
                        }
                        else if (newAvailableInput == "no")
                        {
                            bool newAvailability = (newAvailableInput == "yes");
                            Console.WriteLine($"{itemToEdit.IsAvailable} was changed to {newAvailability}");
                            itemToEdit.IsAvailable = newAvailability;
                            SaveData();
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter 'yes' or 'no'.");
                        }
                    }
                    else if (editChoiceValue == 4)
                    {
                        Console.WriteLine("Edit cancelled.");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Please select a valid option.");
                    }

                }
            }
        }
    }
}

class Program
    {
        static ProcessManager proc = new ProcessManager();

        static void Main(string[] args)
        {

            proc.LoadData();

            string key = "";
            while (key != "5")
            {
                Console.WriteLine("\n1. Add Item | 2. Read List | 3. Delete Item | 4. Edit Item | 5. Exit");
                key = Console.ReadKey().KeyChar.ToString();

                if (key == "1")
                {
                    Console.Clear();
                    proc.AddItem();
                }
                else if (key == "2")
                {
                    Console.Clear();
                    proc.ReadList();
                }
                else if (key == "3")
                {
                    Console.Clear();
                    proc.ItemDelete();
                }
                else if (key == "4")
                {
                    Console.Clear();
                    proc.EditItem();
                }
                else if (key == "5")
                {
                    break;
                }
            }
        }
    }
