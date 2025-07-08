using System;
using YFTWRG_2;
using System.Collections.Generic;
using System.IO;


public class Loader<T> where T : class // inheritance
{
    private readonly string _filePath;

    


    //constructor 
    public Loader(string filePath)
    {
        _filePath = filePath;
    }

    // LoadFile method to load data from text file
    public List<T> LoadFile()
    {
        Parser parser = new Parser();
        var data = new List<T>();

        try
        {
            // Read all lines from the file
            string[] lines = File.ReadAllLines(_filePath);

            // Parse each line and create instances
            foreach (string line in lines)
            {
                string[] columns = line.Split(';');

                T item = parser.Parse(columns) as T;
                data.Add(item);
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error loading file: " + ex.Message);
        }

        return data;
        // not working the catch maybe??? 
    }
}
