using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ScenarioData
{
    // The main intelligence judgment (scenario description)
    public string scenarioText;
    
    // Each category's information (HUMINT, OSINT, SIGINT)
    public CategoryData[] categories = new CategoryData[3];
    
    // Constructor for empty scenario
    public ScenarioData()
    {
        for (int i = 0; i < 3; i++)
        {
            categories[i] = new CategoryData();
        }
    }
}

[Serializable]
public class CategoryData
{
    // Category name (e.g., "Category 1", "Category 2", "Category 3")
    public string categoryName;
    
    // The relevant information for this category
    public string relevantInfo;
    
    // The irrelevant information for this category
    public string irrelevantInfo;
}

// Class to handle loading and managing scenario data
public class ScenarioDataManager
{
    // List of all loaded scenarios
    private List<ScenarioData> scenarios = new List<ScenarioData>();
    
    // Get a specific scenario by index
    public ScenarioData GetScenario(int index)
    {
        if (index >= 0 && index < scenarios.Count)
        {
            return scenarios[index];
        }
        return null;
    }
    
    // Get the total number of scenarios
    public int GetScenarioCount()
    {
        return scenarios.Count;
    }
    
    // Parse CSV data into scenario objects
    public void ParseCSVData(string csvText)
    {
        // Split the CSV into lines
        string[] lines = csvText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        
        // Skip the header row
        if (lines.Length <= 1)
        {
            Debug.LogError("CSV data is empty or only contains a header");
            return;
        }
        
        // Process each scenario (every 3 rows is a single scenario)
        ScenarioData currentScenario = null;
        int categoryIndex = 0;
        
        for (int i = 1; i < lines.Length; i++)
        {
            string[] fields = ParseCSVLine(lines[i]);
            
            // Check if we need to start a new scenario
            if (!string.IsNullOrEmpty(fields[0]))
            {
                // Save previous scenario if exists
                if (currentScenario != null)
                {
                    scenarios.Add(currentScenario);
                }
                
                // Start a new scenario
                currentScenario = new ScenarioData();
                currentScenario.scenarioText = fields[0];
                categoryIndex = 0;
            }
            
            // Make sure we don't exceed our category array
            if (categoryIndex < 3 && currentScenario != null)
            {
                // Set category data
                currentScenario.categories[categoryIndex].categoryName = fields[1];
                currentScenario.categories[categoryIndex].relevantInfo = fields[2];
                currentScenario.categories[categoryIndex].irrelevantInfo = fields[3];
                
                categoryIndex++;
            }
        }
        
        // Add the last scenario
        if (currentScenario != null)
        {
            scenarios.Add(currentScenario);
        }
        
        Debug.Log($"Loaded {scenarios.Count} scenarios from CSV data");
    }
    
    // Helper method to properly parse CSV lines with quoted fields
    private string[] ParseCSVLine(string line)
    {
        List<string> fields = new List<string>();
        bool inQuotes = false;
        string field = "";
        
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            
            if (c == '\"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                fields.Add(field);
                field = "";
            }
            else
            {
                field += c;
            }
        }
        
        // Add the last field
        fields.Add(field);
        
        // Ensure we always have at least 4 columns
        while (fields.Count < 4)
        {
            fields.Add("");
        }
        
        return fields.ToArray();
    }
    
    // Add scenarios from another CSV
    public void AddScenariosFromCSV(string csvText)
    {
        // Save current count
        int previousCount = scenarios.Count;
        
        // Parse and add new scenarios
        ParseCSVData(csvText);
        
        Debug.Log($"Added {scenarios.Count - previousCount} new scenarios. Total: {scenarios.Count}");
    }
    
    // Clear all scenarios
    public void ClearScenarios()
    {
        scenarios.Clear();
    }
}
