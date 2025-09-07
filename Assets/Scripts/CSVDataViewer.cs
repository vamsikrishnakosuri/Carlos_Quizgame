using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Simple utility class to view and load CSV data without modifying GameManager
public class CSVDataViewer : MonoBehaviour
{
    [Header("CSV File Settings")]
    public string csvFileName = "Carlos_RealData_All40.csv";
    
    [Header("UI Elements (Optional)")]
    public TMP_Text displayText;
    public Button loadButton;
    
    // Parsed data from CSV
    private List<IntelligenceScenario> scenarios = new List<IntelligenceScenario>();
    
    // Data structure for intelligence scenario
    [System.Serializable]
    public class IntelligenceScenario
    {
        public string judgment;
        public CategoryInfo[] categories = new CategoryInfo[3];
        
        public IntelligenceScenario()
        {
            for (int i = 0; i < 3; i++)
            {
                categories[i] = new CategoryInfo();
            }
        }
    }
    
    [System.Serializable]
    public class CategoryInfo
    {
        public string categoryName;
        public string relevantInfo;
        public string irrelevantInfo;
    }
    
    void Start()
    {
        // Automatically try to load the data at startup
        LoadCSVData();
        
        // Set up button if assigned
        if (loadButton != null)
        {
            loadButton.onClick.AddListener(LoadCSVData);
        }
    }
    
    public void LoadCSVData()
    {
        // Clear existing data
        scenarios.Clear();
        
        // Determine file paths to try
        string streamingAssetsPath = Path.Combine(Application.streamingAssetsPath, csvFileName);
        string downloadsPath = Path.Combine(System.Environment.GetFolderPath(
            System.Environment.SpecialFolder.UserProfile), "Downloads", csvFileName);
        
        // First try StreamingAssets path
        if (File.Exists(streamingAssetsPath))
        {
            ParseCSV(File.ReadAllText(streamingAssetsPath));
            Debug.Log($"Loaded CSV from StreamingAssets: {scenarios.Count} scenarios");
        }
        // Then try Downloads folder
        else if (File.Exists(downloadsPath))
        {
            ParseCSV(File.ReadAllText(downloadsPath));
            Debug.Log($"Loaded CSV from Downloads: {scenarios.Count} scenarios");
            
            // Optionally copy to StreamingAssets for future use
            try
            {
                if (!Directory.Exists(Application.streamingAssetsPath))
                {
                    Directory.CreateDirectory(Application.streamingAssetsPath);
                }
                File.Copy(downloadsPath, streamingAssetsPath, true);
                Debug.Log("Copied CSV to StreamingAssets folder");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Could not copy CSV to StreamingAssets: {e.Message}");
            }
        }
        else
        {
            Debug.LogError($"CSV file not found at {streamingAssetsPath} or {downloadsPath}");
        }
        
        // Display the data if UI text is assigned
        DisplayScenarioData();
    }
    
    void ParseCSV(string csvText)
    {
        // Split into lines
        string[] lines = csvText.Split('\n');
        
        // Skip header row
        if (lines.Length <= 1)
        {
            Debug.LogError("CSV file is empty or contains only a header");
            return;
        }
        
        // Process data (every 3 rows is a scenario)
        IntelligenceScenario currentScenario = null;
        int categoryIndex = 0;
        
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;
            
            // Parse fields, being careful with quoted values
            string[] fields = ParseCSVLine(line);
            
            // Check if this is the start of a new scenario
            if (!string.IsNullOrEmpty(fields[0]))
            {
                // Save previous scenario if exists
                if (currentScenario != null)
                {
                    scenarios.Add(currentScenario);
                }
                
                // Start a new scenario
                currentScenario = new IntelligenceScenario();
                currentScenario.judgment = fields[0];
                categoryIndex = 0;
            }
            
            // Make sure we have a current scenario and haven't exceeded categories
            if (currentScenario != null && categoryIndex < 3)
            {
                // Set category info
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
    
    void DisplayScenarioData()
    {
        // Display in the UI if assigned
        if (displayText != null)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine($"Loaded {scenarios.Count} intelligence scenarios:");
            sb.AppendLine();
            
            for (int i = 0; i < Mathf.Min(scenarios.Count, 5); i++)  // Show first 5 scenarios
            {
                sb.AppendLine($"Scenario {i+1}: {scenarios[i].judgment}");
                for (int j = 0; j < 3; j++)
                {
                    sb.AppendLine($"  {scenarios[i].categories[j].categoryName}:");
                    sb.AppendLine($"    Relevant: {scenarios[i].categories[j].relevantInfo}");
                    sb.AppendLine($"    Irrelevant: {scenarios[i].categories[j].irrelevantInfo}");
                }
                sb.AppendLine();
            }
            
            if (scenarios.Count > 5)
            {
                sb.AppendLine("...(more scenarios not shown)");
            }
            
            displayText.text = sb.ToString();
        }
        
        // Always log to console
        Debug.Log($"Successfully loaded {scenarios.Count} intelligence scenarios from CSV");
    }
    
    // Public method to get scenario text - can be called from GameManager later
    public string GetScenarioJudgment(int index)
    {
        if (index >= 0 && index < scenarios.Count)
        {
            return scenarios[index].judgment;
        }
        return "Scenario data not available";
    }
    
    // Get relevant or irrelevant info for a specific scenario and category
    public string GetScenarioInfo(int scenarioIndex, int categoryIndex, bool relevant)
    {
        if (scenarioIndex >= 0 && scenarioIndex < scenarios.Count &&
            categoryIndex >= 0 && categoryIndex < 3)
        {
            return relevant ? 
                scenarios[scenarioIndex].categories[categoryIndex].relevantInfo : 
                scenarios[scenarioIndex].categories[categoryIndex].irrelevantInfo;
        }
        return "Info not available";
    }
}
