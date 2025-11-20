using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Runtime.Serialization.Formatters.Binary;

/* ============================================================================
 * CARLOS QUIZ GAME - THREE PHASE FEEDBACK SYSTEM
 * ============================================================================
 * 
 * This game has 39 scenarios divided into THREE PHASES:
 * 
 * CONTROL PHASE (Scenarios 1-13):
 *   - Uses generic feedback based on relevant/irrelevant intelligence selected
 *   - Edit feedback in the "CONTROL PHASE FEEDBACK" section below
 * 
 * EXPERIMENTAL PHASE 1 (Scenarios 14-26):
 *   - Uses custom per-scenario feedback with decision context
 *   - Each scenario has unique feedback describing the decision maker's choice
 *   - Edit feedback in the "EXPERIMENTAL PHASE 1 FEEDBACK" section below
 * 
 * EXPERIMENTAL PHASE 2 (Scenarios 27-39):
 *   - Same as Control Phase (generic feedback)
 *   - Uses the same "CONTROL PHASE FEEDBACK" section
 * 
 * TO EDIT SETTINGS:
 *   1. Timer: Change 'totalTime' variable (line ~171)
 *   2. Phase boundaries: Change 'controlPhaseEnd' and 'experimentalPhase1End' (lines ~174-175)
 *   3. Control Phase feedback: Edit 'controlPhaseFeedback' dictionary (lines ~183-201)
 *   4. Experimental Phase 1 feedback: Edit each scenario in 'experimentalPhase1Feedback' (lines ~207-299)
 * 
 * ============================================================================
 */

[System.Serializable]
public class ExplanationData
{
    public string text;
    public bool isRelevant;

    public ExplanationData(string text, bool isRelevant)
    {
        this.text = text;
        this.isRelevant = isRelevant;
    }
}

[System.Serializable]
public class ExperimentalFeedback
{
    public string decisionContext;
    public string highConfidenceFeedback;
    public string lowConfidenceFeedback;

    public ExperimentalFeedback(string decisionContext, string highConfidenceFeedback, string lowConfidenceFeedback)
    {
        this.decisionContext = decisionContext;
        this.highConfidenceFeedback = highConfidenceFeedback;
        this.lowConfidenceFeedback = lowConfidenceFeedback;
    }
}

public class GameManager : MonoBehaviour
{
    [Header("Participant Information")]
    private string participantID = "";
    
    private string participantNumber = "";
    
    private string saveGamePath;
    
    [Serializable]
    public class GameSaveData
    {
        public int currentScenarioNumber;
        public float remainingTime;
        public string participantID;
        public List<string> explanationSelections = new List<string>();
        public List<string> reviewSelections = new List<string>();
    }
    
    private List<string> explanationSelections = new();
    private List<string> reviewSelections = new();
    private float reviewStartTime;
    private Dictionary<string, float> explanationSelectionTimes = new();
    private Dictionary<string, float> reviewSelectionTimes = new();
    private float explanationPanelStartTime;
    
    [Header("References")]
    public Canvas canvas;

    [Header("Panels")]
    public GameObject welcomePanel;
    public GameObject scenarioReadPanel;
    public GameObject scenarioPlayPanel;
    public GameObject scenarioExplanationPanel;
    public GameObject reviewPanel;
    public GameObject waitingPanel;
    public GameObject feedbackPanel;
    public GameObject dmSpeakPanel;
    public GameObject thankYouPanel;
    private GameObject completionPanel;

    [Header("UI Elements")]
    public TMP_Text welcomeMessageText;
    public TMP_Text waitingMessageText;
    public TMP_Text dmSpeakMessageText;
    public TMP_Text dmSpeakSelectionSummaryText;
    public TMP_Text dmSpeakPreviousSelectionText;
    public Image dmSpeakIcon;
    public Sprite[] dmSpeakAnimationFrames;
    public Button startButton;
    public Button quitButton;
    public Button scenarioQuitButton;
    public TMP_Text scenarioText;
    public TMP_Text timerText;
    public GameObject timerTextObject;
    public TMP_Text usedPointsText;
    public TMP_Text savedPointsText;
    public TMP_Text totalSavedPointsText;
    public TMP_Text feedbackText;
    public Button nextButtonExplanation;
    public Button finalSubmitButton;
    public Button nextScenarioButton;
    public TMP_Text thankYouMessageText;
    public TMP_Text finalScoreText;
    public Button openDataFolderButton;
    public Button dmSpeakNextButton;

    [Header("Base Selection Buttons")]
    public Button humint1ptButton;
    public Button humint2ptButton;
    public Button humint0ptButton;
    public Button osint1ptButton;
    public Button osint2ptButton;
    public Button osint0ptButton;
    public Button sigint1ptButton;
    public Button sigint2ptButton;
    public Button sigint0ptButton;

    [Header("Explanation Tiles")]
    public SelectableTile sendTile1_1pt;
    public SelectableTile sendTile1_2pt;
    public SelectableTile sendTile2_1pt;
    public SelectableTile sendTile2_2pt;
    public SelectableTile sendTile3_1pt;
    public SelectableTile sendTile3_2pt;

    [Header("Review Tiles")]
    public SelectableTile reviewTile1_1pt;
    public SelectableTile reviewTile1_2pt;
    public SelectableTile reviewTile2_1pt;
    public SelectableTile reviewTile2_2pt;
    public SelectableTile reviewTile3_1pt;
    public SelectableTile reviewTile3_2pt;

    private string[] scenarios = new string[]
    {
       "We assess that non-state actors are actively acquiring and weaponizing drones, posing a significant threat to civilian and military targets. The proliferation of these weaponized drones could lead to increased terrorist attacks and destabilize regional security.",
       "We assess that extremist groups are planning to disrupt the upcoming Global Warming Summit, potentially leading to violence and undermining international efforts to address climate change. A successful disruption could derail negotiations and damage global cooperation.",
       "We assess that a major tsunami is imminent in the Indonesian archipelago, posing a significant threat to coastal communities and critical infrastructure. The potential for widespread devastation requires urgent action to mitigate the impact.",
       "We assess that ethnic tensions are escalating in Macedonia, potentially leading to widespread violence and destabilizing the region. The risk of armed conflict between ethnic communities requires urgent attention.",
       "We assess that a major corruption scandal is unfolding in South Africa, involving high-ranking government officials and business leaders. The potential for widespread corruption to undermine public trust and destabilize the country requires urgent attention.",
       "We assess that the UAE government is cracking down on reform movements, potentially leading to increased repression and destabilizing the region. The risk of human rights abuses and political unrest requires urgent attention.",
       "We assess that there is an increased threat of attacks on US diplomatic facilities in Benghazi, Libya, potentially leading to casualties and undermining US interests in the region. The risk of terrorist attacks requires urgent attention.",
       "We assess that a foreign intelligence agency is actively attempting to steal sensitive technology from a US defense contractor. This could compromise national security and give the adversary a significant military advantage.",
       "We assess that a major earthquake is likely to strike a densely populated region in the near future, potentially causing widespread devastation and a humanitarian crisis. The risk of significant casualties and infrastructure damage requires urgent attention.",
       "We assess that a large-scale cyberattack is being planned against critical infrastructure in North America, potentially disrupting essential services and causing widespread chaos. The attack could target power grids, communication networks, and financial institutions, posing a significant threat to national security and public safety.",
       "We assess that a known militant group is planning increased attacks in Kenya, potentially targeting civilian and government infrastructure, including transportation hubs, shopping malls, and government buildings. These attacks pose a significant threat to regional stability.",
       "We assess that the Afghan opium network is expanding, fueling regional instability and funding terrorist activities, particularly those of the Taliban and other extremist groups. This network poses a significant threat to global security and efforts to stabilize Afghanistan.",
       "We assess that Pakistan is redesigning its cruise missile capabilities, potentially enhancing its strategic reach and destabilizing regional security. This development poses a concern for regional stability, particularly for India and US interests in the region.",
       "We assess that Russia is undertaking significant defense reforms, potentially increasing its military capabilities and posing a challenge to regional and global security. These reforms could increase Russia's ability to project military power.",
       "We assess that Radical Islamist political parties in Egypt are gaining influence, potentially destabilizing the country and impacting regional security. This rise in influence could lead to changes in Egypt's domestic and foreign policies, potentially affecting regional stability.",
       "We assess that Russia is increasing its military sales to various countries, potentially destabilizing regional security and undermining US influence. These sales could increase Russia's leverage and threaten US allies and partners.",
       "We assess that political unrest is increasing in Syria, potentially leading to renewed conflict and destabilizing the region. This unrest could escalate into a wider civil war, worsen the humanitarian situation, and create opportunities for extremist groups to gain influence.",
       "We assess that Somali piracy is re-emerging as a threat to international shipping and maritime security. This resurgence could disrupt trade routes and undermine efforts to stabilize the region.",
       "We assess that a potential refugee crisis is looming in North Korea, with potential for mass displacement and humanitarian suffering. This crisis could destabilize the Korean Peninsula.",
       "We assess that Iran is continuing to advance its nuclear program, potentially developing the capability to produce nuclear weapons. This development has the potential of triggering an arms race and increasing the risk of nuclear proliferation.",
       "We assess that ISIS is undergoing a leadership change following the death of its previous leader and that that the new leader is likely to adopt a more aggressive strategy and expand the group's operations.",
       "We assess China is developing new cyber weapons capable of disrupting critical infrastructure in the US. The development of these weapons is probably nearing completion and will possibly be used to attack US infrastructure.",
       "We assess that Russian intelligence agencies are increasing their spy activities in the US, with government officials and defense information likely to be targeted.",
       "We assess that North Korea is actively preparing for a new round of missile tests, likely including long-range missiles capable of reaching the US.",
       "We assess that the Syrian government is continuing to develop and stockpile chemical weapons in violation of international agreements, posing a direct threat to regional stability and potentially enabling their use against civilian populations.",
       "We assess that China is increasing its military presence and aggressive rhetoric towards Taiwan, with a likely objective of intimidating Taiwan and potentially preparing for an invasion.",
       "We assess that Iran is continuing to develop its missile program, posing a direct threat to regional stability and US interests in the Middle East, with a high likelihood of deploying these missiles to support terrorist groups or threaten neighboring countries.",
       "We assess that Russia is developing a state-sponsored cryptocurrency program with the objectives of evading international sanctions and undermining the US dollar, potentially destabilizing global financial markets.",
       "We assess that the Venezuelan government is increasing its ties with hostile nations, likely providing them with access to resources and intelligence, posing a direct threat to US interests and regional stability.",
       "We assess that Hezbollah is actively attempting to acquire advanced weapons systems, including long-range missiles and anti-aircraft systems, posing a significant threat to Israel and US interests in the Middle East and increasing the likelihood of regional conflict.",
       "We assess that tensions are escalating between Russia and Georgia, with increased military activity near the border, raising concerns about a potential Russian military offensive against Georgia. This could destabilize the region, threaten US allies, and disrupt vital trade routes and energy supplies.",
       "We assess that atrocities and human rights abuses are escalating in Darfur, with reports of widespread violence against civilians and mass displacement. This poses a serious threat to regional stability and humanitarian values, potentially leading to further conflict and a worsening humanitarian crisis.",
       "We assess that India is expanding its nuclear missile program, raising concerns about regional stability and potential arms races. This development could increase tensions with neighboring countries, destabilize the regional security balance, and potentially lead to an escalation of existing conflicts.",
       "We assess that political and social unrest is increasing in Zimbabwe, with potential for widespread violence and instability. This could lead to a humanitarian crisis, threaten regional stability, and create opportunities for extremist groups to exploit the situation.",
       "We assess that the upcoming G-8 Summit is a potential target for terrorist attacks and disruptions, posing a significant threat to world leaders, diplomatic efforts, and international security.",
       "We assess that Iraq's oil infrastructure is vulnerable to attacks, potentially disrupting global energy markets and causing significant economic damage. This could destabilize the Iraqi economy, fuel regional conflicts, and negatively impact global energy supplies.",
       "We assess that China is considering a significant revaluation of its currency, the Yuan, which could have major implications for the global economy, including impacts on trade balances, currency exchange rates, and investment flows. This could create economic volatility and uncertainty, potentially impacting US businesses and financial markets.",
       "We assess that there is a potential chemical weapon attack in England, posing a grave threat to public safety and potentially causing mass casualties and widespread panic.",
       "We assess that a clandestine network is smuggling advanced weapons components through a specific city port. The future use of these advanced weapons will threaten regional stability.",
       "We assess that Bolivia is undergoing economic reforms, which could have significant implications for regional stability and US economic interests. These reforms may negatively impact trade relations and the overall business environment in Bolivia, potentially affecting US companies operating in the region."   
    };
    


    private List<Dictionary<string, ExplanationData>> scenarioExplanations = new List<Dictionary<string, ExplanationData>>();
    private Dictionary<SelectableTile, ExplanationData> tileDataMap = new Dictionary<SelectableTile, ExplanationData>();

    // ============================================================================
    // EDIT THESE SETTINGS 
    // ============================================================================
    
    // TIMER SETTING: Change how many seconds each scenario lasts
    private float totalTime = 180f; // Example: 180 = 3 minutes, 300 = 5 minutes, 120 = 2 minutes
    
    // PHASE BOUNDARIES: Set how many scenarios in each phase (Total should = 39)
    private int controlPhaseEnd = 13;           // Control Phase: Scenarios 1-13 (Generic feedback)
    private int experimentalPhase1End = 26;     // Experimental Phase 1: Scenarios 14-26 (Custom per-scenario feedback)
    // Experimental Phase 2: Scenarios 27-39 (Same as Control Phase)
    
    // ============================================================================
    // CONTROL PHASE FEEDBACK (Scenarios 1-13 and 27-39)
    // Generic feedback based on relevant/irrelevant selections
    // Format: (relevant_count, irrelevant_count) -> feedback message
    // ============================================================================
    private Dictionary<(int, int), string> controlPhaseFeedback = new Dictionary<(int, int), string>()
    {
        { (3, 0), "The intelligence changed my mind on the certainty of the intelligence judgment." },
        { (3, 1), "Your intelligence helped me better understand the intelligence judgment." },
        { (3, 2), "Your intelligence was read with interest." },
        { (3, 3), "I appreciate your intelligence report." },
        { (2, 0), "Thank you." },
        { (2, 1), "Your intelligence was reviewed." },
        { (2, 2), "Your report was seen." },
        { (2, 3), "Objective is still unclear." },
        { (1, 0), "I need more information." },
        { (1, 1), "Intelligence was not enough." },
        { (1, 2), "I need more information." },
        { (1, 3), "The intelligence was mostly irrelevant." },
        { (0, 0), "You haven't provided any intelligence." },
        { (0, 1), "The intelligence gathered was of limited value." },
        { (0, 2), "The intelligence was largely unhelpful." },
        { (0, 3), "I was not persuaded by your judgment" }
    };

    // ============================================================================
    // EXPERIMENTAL PHASE 1 FEEDBACK (Scenarios 14-26)
    // Custom script for EACH scenario with decision context
    // ============================================================================
    private Dictionary<int, ExperimentalFeedback> experimentalPhase1Feedback = new Dictionary<int, ExperimentalFeedback>()
    {
        // SCENARIO 14: Edit the decision context and feedback text below
        { 14, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Increasing intelligence gathering on the new ISIS leader. \n2. or implementing immediate security enhancements at potential targets.",
            highConfidenceFeedback: "Based on your intelligence I am very confident that I can increase intelligence gathering on the new ISIS leader.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 15: Edit the decision context and feedback text below
        { 15, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Deploying additional resources to monitor the situation. \n2. or waiting for more intelligence before taking action.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in deploying additional resources to monitor the situation.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 16: Edit the decision context and feedback text below
        { 16, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Initiating diplomatic interventions. \n2. or preparing military contingency plans.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in initiating diplomatic interventions.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 17: Edit the decision context and feedback text below
        { 17, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Increasing surveillance operations. \n2. or implementing defensive security measures.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in increasing surveillance operations.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 18: Edit the decision context and feedback text below
        { 18, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Allocating resources to counter the threat. \n2. or focusing on intelligence collection for better assessment.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in allocating resources to counter the threat.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 19: Edit the decision context and feedback text below
        { 19, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Coordinating with regional partners. \n2. or conducting independent operations.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in coordinating with regional partners.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 20: Edit the decision context and feedback text below
        { 20, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Implementing preventive measures. \n2. or maintaining current security posture.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in implementing preventive measures.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 21: Edit the decision context and feedback text below
        { 21, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Escalating security protocols. \n2. or gathering more intelligence before acting.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in escalating security protocols.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 22: Edit the decision context and feedback text below
        { 22, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Increasing cyber defense measures. \n2. or focusing on physical security enhancements.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in increasing cyber defense measures.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 23: Edit the decision context and feedback text below
        { 23, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Deploying counterintelligence operations. \n2. or strengthening existing intelligence networks.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in deploying counterintelligence operations.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 24: Edit the decision context and feedback text below
        { 24, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Initiating crisis response protocols. \n2. or conducting further threat assessment.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in initiating crisis response protocols.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 25: Edit the decision context and feedback text below
        { 25, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Activating emergency response teams. \n2. or continuing monitoring operations.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in activating emergency response teams.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )},
        
        // SCENARIO 26: Edit the decision context and feedback text below
        { 26, new ExperimentalFeedback(
            decisionContext: "I needed information that would help me to decide between either: \n1. Authorizing operational interventions. \n2. or maintaining surveillance without direct action.",
            highConfidenceFeedback: "Based on your intelligence I am very confident in authorizing operational interventions.",
            lowConfidenceFeedback: "The report you sent had some distractions that made me uncertain on how to interpret the intelligence judgement."
        )}
    };

    private int currentScenarioIndex = 0;
    private int scenarioNumber = 1;
    private float timeRemaining;
    private bool isTimerRunning = false;
    
    private Dictionary<(int, int), string> GetCurrentFeedbackMessages()
    {
        return controlPhaseFeedback;
    }
    private float scenarioStartTime;
    private int[] selectedPoints = new int[3] { -1, -1, -1 };
    private int totalSavedPoints = 0;
    private string csvFilePath;

    void Start()
    {
        Screen.fullScreen = false;
        Screen.SetResolution(1920, 1080, false);

        saveGamePath = Path.Combine(Application.persistentDataPath, "savedgame.dat");
        
        LoadExplanationsFromCSV();
        
        Debug.Log($"Loaded explanation data for {scenarios.Length} scenarios from CSV");
        timerTextObject.SetActive(false);
        scenarioReadPanel.SetActive(false);
        scenarioPlayPanel.SetActive(false);
        scenarioExplanationPanel.SetActive(false);
        reviewPanel.SetActive(false);
        feedbackPanel.SetActive(false);
        thankYouPanel.SetActive(false);
        
        welcomePanel.SetActive(true);
        
        if (welcomeMessageText != null)
        {
            welcomeMessageText.text = "Review each Intelligence Judgment carefully.\n\n" +
                                    "Gather Intelligence Items using your resource points.\n\n" +
                                    "Review Intelligence Items.\n\n" +
                                    "Send pertinent Intelligence Items to the Decision Maker.";
        }
        if (startButton != null)
        {
            startButton.onClick.AddListener(StartQuiz);
            
            ColorBlock startColors = startButton.colors;
            startColors.highlightedColor = new Color(0.2f, 0.8f, 0.2f);
            startColors.pressedColor = new Color(0.1f, 0.7f, 0.1f);
            startButton.colors = startColors;
        }
        
        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
            
            ColorBlock quitColors = quitButton.colors;
            quitColors.highlightedColor = new Color(0.8f, 0.2f, 0.2f);
            quitColors.pressedColor = new Color(0.7f, 0.1f, 0.1f);
            quitButton.colors = quitColors;
        }
        
        SetButtonHoverColor(humint0ptButton);
        SetButtonHoverColor(humint1ptButton);
        SetButtonHoverColor(humint2ptButton);
        SetButtonHoverColor(osint0ptButton);
        SetButtonHoverColor(osint1ptButton);
        SetButtonHoverColor(osint2ptButton);
        SetButtonHoverColor(sigint0ptButton);
        SetButtonHoverColor(sigint1ptButton);
        SetButtonHoverColor(sigint2ptButton);
        
        SetButtonHoverColor(nextButtonExplanation);
        SetButtonHoverColor(finalSubmitButton);
        SetButtonHoverColor(nextScenarioButton);
        
        if (scenarioQuitButton != null)
        {
            scenarioQuitButton.onClick.AddListener(QuitGame);
            
            ColorBlock scenarioQuitColors = scenarioQuitButton.colors;
            scenarioQuitColors.highlightedColor = new Color(0.8f, 0.2f, 0.2f);
            scenarioQuitColors.pressedColor = new Color(0.7f, 0.1f, 0.1f);
            scenarioQuitButton.colors = scenarioQuitColors;
        }
        
        Button nextButton = scenarioReadPanel.GetComponentInChildren<Button>();
        if (nextButton != null && nextButton != scenarioQuitButton)
        {
            nextButton.onClick.AddListener(OnScenarioReadNext);
            
            ColorBlock nextColors = nextButton.colors;
            nextColors.highlightedColor = new Color(0.2f, 0.8f, 0.2f);
            nextColors.pressedColor = new Color(0.1f, 0.7f, 0.1f);
            nextButton.colors = nextColors;
        }
        
        SelectableTile[] tiles = {
            sendTile1_1pt, sendTile1_2pt, sendTile2_1pt, sendTile2_2pt, sendTile3_1pt, sendTile3_2pt,
            reviewTile1_1pt, reviewTile1_2pt, reviewTile2_1pt, reviewTile2_2pt, reviewTile3_1pt, reviewTile3_2pt
        };
        
        foreach (var tile in tiles)
        {
            tile.OnTileSelectionChanged += OnTileSelectionChanged;
        }

        if (nextButtonExplanation != null)
            nextButtonExplanation.gameObject.SetActive(false);

        humint1ptButton.onClick.AddListener(() => SelectOption(0, 1));
        humint2ptButton.onClick.AddListener(() => SelectOption(0, 2));
        if (humint0ptButton != null) {
            humint0ptButton.onClick.AddListener(() => SelectOption(0, 0));
        }
        
        osint1ptButton.onClick.AddListener(() => SelectOption(1, 1));
        osint2ptButton.onClick.AddListener(() => SelectOption(1, 2));
        if (osint0ptButton != null) {
            osint0ptButton.onClick.AddListener(() => SelectOption(1, 0));
        }
        
        sigint1ptButton.onClick.AddListener(() => SelectOption(2, 1));
        sigint2ptButton.onClick.AddListener(() => SelectOption(2, 2));
        if (sigint0ptButton != null) {
            sigint0ptButton.onClick.AddListener(() => SelectOption(2, 0));
        }
        nextButtonExplanation.onClick.AddListener(OnNextExplanation);
        finalSubmitButton.onClick.AddListener(OnFinalSubmit);
        nextScenarioButton.onClick.AddListener(LoadNextScenario);


for (int i = 0; i < scenarios.Length; i++) {
    scenarioExplanations.Add(new Dictionary<string, ExplanationData>());
}

        if (string.IsNullOrEmpty(participantID))
        {
            int lastNumber = PlayerPrefs.GetInt("LastParticipantNumber", 0);
            int newNumber = lastNumber + 1;
            
            PlayerPrefs.SetInt("LastParticipantNumber", newNumber);
            PlayerPrefs.Save();
            
            participantNumber = newNumber.ToString("D3");
            participantID = participantNumber;
            Debug.Log($"Created participant ID: {participantID}");
        }
        
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        csvFilePath = Path.Combine(Application.persistentDataPath, $"Participant_{participantNumber}_{timestamp}.csv");
        Debug.Log($"CSV file created at: {csvFilePath}");
        File.WriteAllText(csvFilePath, $"ParticipantID: {participantID}\n");
        File.AppendAllText(csvFilePath, "ScenarioNumber,ScenarioText,Explanation_Selected,Explanation_TimeStamp,Explanation_TimeTaken_sec,ExplanationSelectionDetails,Review_Selected,Review_TimeStamp,Review_TimeTaken_sec,ReviewSelectionDetails,UsedPoints,SavedPoints,TotalTimeTaken_sec,CompletionTimeStamp,FeedbackGiven,TotalSavedPoints\n");
    }

    void Update()
    {
        if (isTimerRunning)
        {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                isTimerRunning = false;
                
                // Instead of showing explanations, skip directly to the next scenario
                Debug.Log("Time ran out - skipping to next scenario");
                
                // Skip all intermediate screens and give default feedback message
                string defaultFeedback = "Time expired for this scenario.";
                RecordScenarioResults(defaultFeedback);
                LoadNextScenario();
            }
            UpdateTimerUI();
        }
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerText.text = $"Time: {minutes}:{seconds:D2}";
    }

    // Helper method to reset tiles for a new scenario - used by the LoadNextScenario method
    private void ResetTilesForNewScenario()
    {
        // Reset all tiles to their initial state
        // This ensures a clean slate for each new scenario
        SelectableTile[] allTiles = {
            sendTile1_1pt, sendTile1_2pt,
            sendTile2_1pt, sendTile2_2pt,
            sendTile3_1pt, sendTile3_2pt,
            reviewTile1_1pt, reviewTile1_2pt,
            reviewTile2_1pt, reviewTile2_2pt,
            reviewTile3_1pt, reviewTile3_2pt
        };
        
        foreach (var tile in allTiles)
        {
            if (tile != null)
            {
                // Reset the tile state by just changing the color directly
                // since we can't access the private isSelected field
                
                // If there's an image component, set it back to normal color
                Image tileImage = tile.GetComponent<Image>();
                if (tileImage != null)
                {
                    tileImage.color = Color.white;
                }
                
                // Trigger the click event as a workaround if needed
                Button button = tile.GetComponent<Button>();
                if (button != null && tileImage.color != Color.white)
                {
                    button.onClick.Invoke();
                }
            }
        }
    }
    
    // Helper method to show the game completion screen
    private void ShowGameComplete()
    {
        // Hide all game panels
        welcomePanel.SetActive(false);
        scenarioReadPanel.SetActive(false);
        scenarioPlayPanel.SetActive(false);
        scenarioExplanationPanel.SetActive(false);
        waitingPanel.SetActive(false);
        feedbackPanel.SetActive(false);
        reviewPanel.SetActive(false);
        dmSpeakPanel.SetActive(false);
        if (thankYouPanel != null) {
            thankYouPanel.SetActive(false);
        }
        
        // Create and display a completion panel if it doesn't exist yet
        if (completionPanel == null)
        {
            // Create a new panel
            GameObject panel = new GameObject("CompletionPanel");
            panel.transform.SetParent(canvas.transform, false);
            
            // Add a panel background
            RectTransform panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(600, 400);
            
            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0, 0, 0, 0.9f);
            
            // Add a title
            GameObject titleObj = new GameObject("CompletionTitle");
            titleObj.transform.SetParent(panel.transform, false);
            
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 0.9f);
            titleRect.anchorMax = new Vector2(0.5f, 0.9f);
            titleRect.sizeDelta = new Vector2(400, 50);
            
            TMP_Text titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "Task Complete!";
            titleText.fontSize = 36;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.white;
            
            // Add completion message
            GameObject messageObj = new GameObject("CompletionMessage");
            messageObj.transform.SetParent(panel.transform, false);
            
            RectTransform messageRect = messageObj.AddComponent<RectTransform>();
            messageRect.anchorMin = new Vector2(0.5f, 0.5f);
            messageRect.anchorMax = new Vector2(0.5f, 0.5f);
            messageRect.sizeDelta = new Vector2(500, 200);
            
            TMP_Text messageText = messageObj.AddComponent<TextMeshProUGUI>();
            messageText.text = $"Thank you for your participation!\n\nTotal points saved: {totalSavedPoints}";
            messageText.fontSize = 24;
            messageText.alignment = TextAlignmentOptions.Center;
            messageText.color = Color.white;
            
            // Add a button to exit
            GameObject buttonObj = new GameObject("ExitButton");
            buttonObj.transform.SetParent(panel.transform, false);
            
            RectTransform buttonRect = buttonObj.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.1f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.1f);
            buttonRect.sizeDelta = new Vector2(200, 50);
            
            Image buttonImage = buttonObj.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.6f, 0.2f);
            
            Button exitButton = buttonObj.AddComponent<Button>();
            exitButton.targetGraphic = buttonImage;
            
            GameObject buttonTextObj = new GameObject("ButtonText");
            buttonTextObj.transform.SetParent(buttonObj.transform, false);
            
            RectTransform textRect = buttonTextObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            
            TMP_Text buttonText = buttonTextObj.AddComponent<TextMeshProUGUI>();
            buttonText.text = "EXIT";
            buttonText.fontSize = 24;
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.color = Color.white;
            
            // Add click handler to exit the application
            exitButton.onClick.AddListener(() => { Application.Quit(); });
            
            // Save reference to the panel
            completionPanel = panel;
        }
        else
        {
            // Just activate the existing panel
            completionPanel.SetActive(true);
        }
        
        // Log completion
        Debug.Log("Game completed!");
    }

    // Load real explanation data from the CSV for all 40 scenarios
    private void InitializeExplanationData()
    {
        // Clear any existing data
        scenarioExplanations.Clear();
        // Path to CSV file
        string csvPath = "c:\\Users\\kosur\\Downloads\\Carlos_RealData_All40.csv";
        
        // Check if file exists
        if (!File.Exists(csvPath))
        {
            Debug.LogError("CSV file not found at: " + csvPath);
            CreateDefaultExplanationData();
            return;
        }
        
        try
        {
            // Read CSV file
            string[] lines = File.ReadAllLines(csvPath);
            
            // Skip header line
            int scenarioIndex = 0;
            string currentScenarioText = "";
            Dictionary<string, ExplanationData> currentExplanationDict = null;
            
            // Process each line
            for (int i = 1; i < lines.Length; i++)
            {
                // Skip empty lines
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;
                
                // Split the line by commas, but handle commas within quotes
                List<string> values = new List<string>();
                bool inQuotes = false;
                string currentValue = "";
                
                for (int charIndex = 0; charIndex < lines[i].Length; charIndex++)
                {
                    char c = lines[i][charIndex];
                    
                    if (c == '"')
                    {
                        inQuotes = !inQuotes;
                    }
                    else if (c == ',' && !inQuotes)
                    {
                        // End of value
                        values.Add(currentValue.Trim());
                        currentValue = "";
                    }
                    else
                    {
                        currentValue += c;
                    }
                }
                
                // Add the last value
                values.Add(currentValue.Trim());
                
                // Check if this is a new scenario or a continuation
                if (!string.IsNullOrEmpty(values[0]))
                {
                    // New scenario
                    currentScenarioText = values[0];
                    currentExplanationDict = new Dictionary<string, ExplanationData>();
                    scenarioExplanations.Add(currentExplanationDict);
                    scenarioIndex++;
                }
                
                // Process category information
                if (values.Count >= 4 && !string.IsNullOrEmpty(values[1]))
                {
                    string category = values[1];
                    string relevantInfo = values[2];
                    string irrelevantInfo = values[3];
                    
                    // Determine category number (1, 2, or 3)
                    int categoryNum = 0;
                    if (category.Contains("1"))
                        categoryNum = 1;
                    else if (category.Contains("2"))
                        categoryNum = 2;
                    else if (category.Contains("3"))
                        categoryNum = 3;
                    
                    if (categoryNum > 0)
                    {
                        // Add relevant and irrelevant info to the dictionary
                        currentExplanationDict.Add($"{categoryNum}_1", new ExplanationData(relevantInfo, true));
                        currentExplanationDict.Add($"{categoryNum}_2", new ExplanationData(irrelevantInfo, false));
                    }
                }
            }
            
            Debug.Log($"Successfully loaded explanation data for {scenarioIndex} scenarios from CSV");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error reading CSV file: {e.Message}");
            CreateDefaultExplanationData();
        }
    }
    
    // Create default explanation data if CSV loading fails
    private void CreateDefaultExplanationData()
    {
        Debug.Log("Creating default explanation data");
        
        // Clear any existing data
        scenarioExplanations.Clear();
        
        // Create default data for each scenario
        for (int i = 0; i < scenarios.Length; i++)
        {
            var explanationDict = new Dictionary<string, ExplanationData>();
            
            // Add default explanation data for each category
            // Category 1 (HUMINT)
            explanationDict.Add("1_1", new ExplanationData("HUMINT: Relevant information for this scenario.", true));
            explanationDict.Add("1_2", new ExplanationData("HUMINT: Less relevant information for this scenario.", false));
            
            // Category 2 (OSINT)
            explanationDict.Add("2_1", new ExplanationData("OSINT: Relevant information for this scenario.", true));
            explanationDict.Add("2_2", new ExplanationData("OSINT: Less relevant information for this scenario.", false));
            
            // Category 3 (SIGINT)
            explanationDict.Add("3_1", new ExplanationData("SIGINT: Relevant information for this scenario.", true));
            explanationDict.Add("3_2", new ExplanationData("SIGINT: Less relevant information for this scenario.", false));
            
            scenarioExplanations.Add(explanationDict);
        }
    }
    
    // Start the quiz from welcome panel
    void StartQuiz()
    {
        // Hide welcome panel
        welcomePanel.SetActive(false);
        
        // Show first scenario
        if (currentScenarioIndex < scenarios.Length)
        {
            // Display scenario number at the top, followed by the scenario text
            scenarioText.text = $"Scenario {scenarioNumber}\n\n{scenarios[currentScenarioIndex]}";
            scenarioReadPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("No scenarios loaded!");
        }
        
        // Set up default participant ID if not already set
        if (string.IsNullOrEmpty(participantID))
        {
            // Get the last participant number from PlayerPrefs and increment it
            int lastNumber = PlayerPrefs.GetInt("LastParticipantNumber", 0);
            int newNumber = lastNumber + 1;
            
            // Save the new number for next session
            PlayerPrefs.SetInt("LastParticipantNumber", newNumber);
            PlayerPrefs.Save();
            
            // Format as 3-digit number (001, 002, etc.)
            participantNumber = newNumber.ToString("D3");
            participantID = participantNumber;
            Debug.Log($"Created participant ID at quiz start: {participantID}");
            
            // Create CSV file
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            csvFilePath = Path.Combine(Application.persistentDataPath, $"Participant_{participantNumber}_{timestamp}.csv");
            Debug.Log($"CSV file created at: {csvFilePath}");
            
            // Include participant ID in first row of CSV file
            File.WriteAllText(csvFilePath, $"ParticipantID: {participantID}\n");
            File.AppendAllText(csvFilePath, "ScenarioNumber,ScenarioText,Explanation_Selected,Explanation_TimeStamp,Explanation_TimeTaken_sec,ExplanationSelectionDetails,Review_Selected,Review_TimeStamp,Review_TimeTaken_sec,ReviewSelectionDetails,UsedPoints,SavedPoints,TotalTimeTaken_sec,CompletionTimeStamp,FeedbackGiven,TotalSavedPoints\n");
        }
    }
    
    // Quit the application
    void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    
    // Helper method to highlight the selected point button in green
    private void HighlightSelectedButton(int baseIndex, int points)
    {
        // Define the green color for selected buttons
        Color selectedColor = new Color(0.2f, 0.8f, 0.2f); // Green
        Color normalColor = Color.white; // Normal button color
        
        // Get the buttons for the selected category
        Button[] categoryButtons = null;
        
        // Select the appropriate set of buttons based on baseIndex
        switch (baseIndex)
        {
            case 0: // HUMINT
                categoryButtons = new Button[] { humint0ptButton, humint1ptButton, humint2ptButton };
                break;
            case 1: // OSINT
                categoryButtons = new Button[] { osint0ptButton, osint1ptButton, osint2ptButton };
                break;
            case 2: // SIGINT
                categoryButtons = new Button[] { sigint0ptButton, sigint1ptButton, sigint2ptButton };
                break;
        }
        
        // If we got valid buttons, update their colors
        if (categoryButtons != null)
        {
            // Reset all buttons in this category to normal color
            foreach (Button button in categoryButtons)
            {
                if (button != null)
                {
                    Image buttonImage = button.GetComponent<Image>();
                    if (buttonImage != null)
                    {
                        buttonImage.color = normalColor;
                    }
                }
            }
            
            // Set the selected button to green
            if (points >= 0 && points < categoryButtons.Length)
            {
                Button selectedButton = categoryButtons[points];
                if (selectedButton != null)
                {
                    Image buttonImage = selectedButton.GetComponent<Image>();
                    if (buttonImage != null)
                    {
                        buttonImage.color = selectedColor;
                    }
                }
            }
        }
    }
    
    // Helper method to set green hover color for buttons
    private void SetButtonHoverColor(Button button)
    {
        if (button != null)
        {
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.2f, 0.8f, 0.2f); // Green hover color
            colors.pressedColor = new Color(0.1f, 0.7f, 0.1f); // Darker green when pressed
            button.colors = colors;
        }
    }
    
    public void OpenDataFolder()
    {
        string path = Application.persistentDataPath;
        try
        {
            // Try to open using OS-specific methods
            if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
            {
                // On Windows, use Process.Start
                System.Diagnostics.Process.Start("explorer.exe", path);
            }
            else
            {
                // On other platforms, try a more generic approach
                Application.OpenURL("file://" + path);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to open data folder: " + e.Message);
            // If the system method fails, at least show the path in the console
            Debug.Log("Data Path: " + path);
        }
    }
    
    // Method to load explanation data from CSV file
    private void LoadExplanationsFromCSV()
    {
        // Clear existing data
        scenarioExplanations.Clear();
        
        // Create empty dictionaries for each scenario
        for (int i = 0; i < scenarios.Length; i++) {
            scenarioExplanations.Add(new Dictionary<string, ExplanationData>());
        }
        
        // Try to load from StreamingAssets path
        string csvFileName = "Carlos_RealData_All40.csv";
        string streamingAssetsPath = Path.Combine(Application.streamingAssetsPath, csvFileName);
        string downloadsPath = Path.Combine(System.Environment.GetFolderPath(
            System.Environment.SpecialFolder.UserProfile), "Downloads", csvFileName);
            
        string csvContent = "";
        
        // First try StreamingAssets path (this should be the primary source)
        if (File.Exists(streamingAssetsPath))
        {
            csvContent = File.ReadAllText(streamingAssetsPath);
            Debug.Log($"Loaded CSV from StreamingAssets: {streamingAssetsPath}");
        }
        // Then try Downloads folder as fallback
        else if (File.Exists(downloadsPath))
        {
            csvContent = File.ReadAllText(downloadsPath);
            Debug.Log($"Loaded CSV from Downloads: {downloadsPath}");
            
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
            return;
        }
        
        // Parse CSV data
        string[] lines = csvContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        
        // Skip header line
        if (lines.Length <= 1)
        {
            Debug.LogError("CSV file is empty or only contains a header");
            return;
        }
        
        // Process data (every 3 rows is a scenario)
        int scenarioIndex = 0;
        int categoryIndex = 0;
        
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;
            
            // Parse fields, being careful with quoted values
            string[] fields = ParseCSVLine(line);
            
            // Check if this is the start of a new scenario (non-empty judgment field)
            if (!string.IsNullOrEmpty(fields[0]))
            {
                // Check if we're exceeding our scenario count
                if (scenarioIndex >= scenarioExplanations.Count)
                {
                    Debug.LogWarning("CSV contains more scenarios than expected, ignoring extras");
                    break;
                }
                
                // Start a new scenario
                categoryIndex = 0;
            }
            
            // Make sure we have a current scenario and haven't exceeded categories
            if (scenarioIndex < scenarioExplanations.Count && categoryIndex < 3)
            {
                // Category name (HUMINT, OSINT, SIGINT)
                string categoryName = fields[1];
                
                // Add relevant and irrelevant information to the explanation data
                string key1 = $"{categoryIndex+1}_1"; // Relevant info key (e.g., "1_1")
                string key2 = $"{categoryIndex+1}_2"; // Irrelevant info key (e.g., "1_2")
                
                scenarioExplanations[scenarioIndex][key1] = new ExplanationData(fields[2], true); // Relevant info
                scenarioExplanations[scenarioIndex][key2] = new ExplanationData(fields[3], false); // Irrelevant info
                
                categoryIndex++;
                
                // If we've processed all 3 categories for this scenario, move to next scenario
                if (categoryIndex >= 3)
                {
                    scenarioIndex++;
                }
            }
        }
        
        Debug.Log($"Loaded explanations for {scenarioIndex} scenarios from CSV");
        
        // Handle any missing data with defaults
        for (int i = 0; i < scenarioExplanations.Count; i++)
        {
            for (int c = 0; c < 3; c++) // 3 categories (HUMINT, OSINT, SIGINT)
            {
                string key1 = $"{c+1}_1";
                string key2 = $"{c+1}_2";
                
                if (!scenarioExplanations[i].ContainsKey(key1))
                {
                    scenarioExplanations[i][key1] = new ExplanationData($"Relevant info for category {c+1} not found", true);
                }
                
                if (!scenarioExplanations[i].ContainsKey(key2))
                {
                    scenarioExplanations[i][key2] = new ExplanationData($"Irrelevant info for category {c+1} not found", false);
                }
            }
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
    
    // Handle the next button click on the scenario read panel
    private void OnScenarioReadNext()
    {
        // Hide the read panel
        scenarioReadPanel.SetActive(false);
        
        // Show the play panel and start the scenario
        scenarioPlayPanel.SetActive(true);
        
        // Show timer text object
        if (timerTextObject != null)
            timerTextObject.SetActive(true);
        
        // Reset point selections for the new scenario
        selectedPoints = new int[3] { -1, -1, -1 };
        
        // Start the timer
        timeRemaining = totalTime;
        isTimerRunning = true;
        scenarioStartTime = Time.time;
        
        // Update the UI
        UpdatePointDisplay();
        
        // Record that we've moved to the next phase
        Debug.Log($"Started scenario {scenarioNumber} gameplay");
    }
    
    // Update the UI display for points (used/saved)
    private void UpdatePointDisplay()
    {
        // Calculate used points (sum of all points spent, ignoring negative values which mean no selection)
        int usedPoints = 0;
        foreach (int points in selectedPoints)
        {
            if (points > 0) // Only count positive selections
                usedPoints += points;
        }
        
        // Calculate saved points (maximum possible - used)
        int savedPoints = 6 - usedPoints; // Maximum of 6 points per scenario (2 points per category × 3 categories)
        
        // Update UI text
        if (usedPointsText != null)
            usedPointsText.text = $"Used: {usedPoints} pts";
        
        if (savedPointsText != null)
            savedPointsText.text = $"Saved: {savedPoints} pts";
        
        // Update timer display
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerText.text = $"Time: {minutes:00}:{seconds:00}";
        }
    }
    
    private void OnScenarioLoad()
    {
        // If this is the first scenario (game start), make sure we have a participant ID
        if (scenarioNumber == 1 && string.IsNullOrEmpty(participantID))
        {
            // Get the last participant number from PlayerPrefs and increment it
            int lastNumber = PlayerPrefs.GetInt("LastParticipantNumber", 0);
            int newNumber = lastNumber + 1;
            
            // Save the new number for next session
            PlayerPrefs.SetInt("LastParticipantNumber", newNumber);
            PlayerPrefs.Save();
            
            // Format as 3-digit number (001, 002, etc.)
            participantNumber = newNumber.ToString("D3");
            participantID = participantNumber;
            Debug.Log($"Created participant ID at game start: {participantID}");
        }
        
        scenarioReadPanel.SetActive(false);
        scenarioPlayPanel.SetActive(true);
        timerTextObject.SetActive(true);
        scenarioStartTime = Time.time;
        StartTimer();
    }

    void StartTimer()
    {
        timeRemaining = totalTime;
        isTimerRunning = true;
        UpdatePointsUI();
    }

    void SelectOption(int baseIndex, int points)
    {
        // Store the selected points for this base
        selectedPoints[baseIndex] = points;
        
        // Update the UI to show points used/saved
        UpdatePointsUI();
        
        // Set the selected button to green and reset others
        HighlightSelectedButton(baseIndex, points);


        if (selectedPoints[0] != -1 && selectedPoints[1] != -1 && selectedPoints[2] != -1)
        {
            scenarioPlayPanel.SetActive(false);
            scenarioExplanationPanel.SetActive(true);
            
            if (nextButtonExplanation != null)
            {
                nextButtonExplanation.gameObject.SetActive(true);
                nextButtonExplanation.interactable = true;
            }
            
            ShowExplanations();
        }
    }

    // Method to properly calculate points when using 0pt buttons
    void UpdatePointsUI()
    {
        // Calculate used points, treating -1 (unselected) as 0
        int used = 0;
        for (int i = 0; i < selectedPoints.Length; i++)
        {
            // Only add points if a selection has been made (not -1)
            if (selectedPoints[i] >= 0)
            {
                used += selectedPoints[i];
            }
        }
        
        int saved = 6 - used;
        usedPointsText.text = $"Used: {used} / 6";
        savedPointsText.text = $"Saved: {saved} / 6";
        
        // Update the total saved points display
        if (totalSavedPointsText != null)
        {
            totalSavedPointsText.text = $"Total Saved: {totalSavedPoints}";
        }
    }

    void ResetAllTiles()
    {
        tileDataMap.Clear();
        SelectableTile[] tiles = {
            sendTile1_1pt, sendTile1_2pt, sendTile2_1pt, sendTile2_2pt, sendTile3_1pt, sendTile3_2pt,
            reviewTile1_1pt, reviewTile1_2pt, reviewTile2_1pt, reviewTile2_2pt, reviewTile3_1pt, reviewTile3_2pt
        };

        foreach (var tile in tiles)
        {
            // Unsubscribe from existing events first
            tile.OnTileSelectionChanged -= OnTileSelectionChanged;
            // Subscribe to tile selection events
            tile.OnTileSelectionChanged += OnTileSelectionChanged;
            
            tile.SetSelected(false);
            tile.gameObject.SetActive(false);
        }
    }

    void ShowExplanations()
    {
        // First deactivate the play panel and activate the explanation panel
        scenarioPlayPanel.SetActive(false);
        scenarioExplanationPanel.SetActive(true);
        
        // Make sure timer is visible
        if (timerTextObject != null)
            timerTextObject.SetActive(true);
        
        // Record the time when explanation panel is shown
        explanationPanelStartTime = Time.time;
        
        // Always clear all tiles first
        ResetAllTiles();

        // Make sure we don't try to access a scenario that doesn't exist
        if (currentScenarioIndex < 0 || currentScenarioIndex >= scenarioExplanations.Count)
        {
            Debug.LogError($"Invalid scenario index: {currentScenarioIndex}. Total scenarios: {scenarioExplanations.Count}");
            return;
        }

        // Get the current scenario explanations
        var currentMap = scenarioExplanations[currentScenarioIndex];

        // Check if all three options are 0pt selections
        bool allZeros = (selectedPoints[0] == 0 && selectedPoints[1] == 0 && selectedPoints[2] == 0);
        Debug.Log($"All zeros selection: {allZeros}");
        
        if (!allZeros)
        {
            ShowTilesForBase(0, sendTile1_1pt, sendTile1_2pt, "1_1", "1_2", currentMap);
            ShowTilesForBase(1, sendTile2_1pt, sendTile2_2pt, "2_1", "2_2", currentMap);
            ShowTilesForBase(2, sendTile3_1pt, sendTile3_2pt, "3_1", "3_2", currentMap);
        }
        else
        {
            sendTile1_1pt.gameObject.SetActive(false);
            sendTile1_2pt.gameObject.SetActive(false);
            sendTile2_1pt.gameObject.SetActive(false);
            sendTile2_2pt.gameObject.SetActive(false);
            sendTile3_1pt.gameObject.SetActive(false);
            sendTile3_2pt.gameObject.SetActive(false);
        }
        
        if (nextButtonExplanation != null)
        {
            nextButtonExplanation.gameObject.SetActive(true);
            nextButtonExplanation.interactable = true;
        }
    }

    void ShowTilesForBase(int baseIndex, SelectableTile tile1, SelectableTile tile2, string key1, string key2, Dictionary<string, ExplanationData> map)
    {
        int points = selectedPoints[baseIndex];
        
        // Safety check for null or missing keys
        if (!map.ContainsKey(key1) || !map.ContainsKey(key2))
        {
            Debug.LogError($"Missing keys for scenario {currentScenarioIndex}, base {baseIndex}: {key1}, {key2}");
            tile1.gameObject.SetActive(false);
            tile2.gameObject.SetActive(false);
            return;
        }
        
        if (points == 1)
        {
            bool useRelevantInfo = UnityEngine.Random.value < 0.5f;
            string keyToUse = useRelevantInfo ? key1 : key2;
            
            tile1.SetText(map[keyToUse].text);
            tile1.gameObject.SetActive(true);
            tileDataMap[tile1] = map[keyToUse];
            tile2.gameObject.SetActive(false);
        }
        else if (points == 2)
        {
            bool trueOnTop = UnityEngine.Random.value < 0.5f;
            
            if (trueOnTop) {
                tile1.SetText(map[key1].text);
                tile2.SetText(map[key2].text);
                tile1.gameObject.SetActive(true);
                tile2.gameObject.SetActive(true);
                tileDataMap[tile1] = map[key1];
                tileDataMap[tile2] = map[key2];
            } else {
                tile1.SetText(map[key2].text);
                tile2.SetText(map[key1].text);
                tile1.gameObject.SetActive(true);
                tile2.gameObject.SetActive(true);
                tileDataMap[tile1] = map[key2];
                tileDataMap[tile2] = map[key1];
            }
        }
        else if (points == 0)
        {
            tile1.gameObject.SetActive(false);
            tile2.gameObject.SetActive(false);
        }
        else
        {
            tile1.gameObject.SetActive(false);
            tile2.gameObject.SetActive(false);
        }
    }

    // Handle tile selection events
    private void OnTileSelectionChanged(string tileText, bool isSelected)
    {
        // Make sure we have a valid text before proceeding
        if (string.IsNullOrEmpty(tileText))
        {
            Debug.LogWarning("Attempted to track selection with empty text");
            return;
        }
        
        if (scenarioExplanationPanel.activeSelf)
        {
            if (isSelected)
            {
                explanationSelectionTimes[tileText] = Time.time - explanationPanelStartTime;
                
                if (!explanationSelections.Contains(tileText))
                {
                    explanationSelections.Add(tileText);
                }
            }
            else
            {
                explanationSelections.Remove(tileText);
                explanationSelectionTimes.Remove(tileText);
            }
        }
        else if (reviewPanel.activeSelf)
        {
            if (isSelected)
            {
                reviewSelectionTimes[tileText] = Time.time - reviewStartTime;
            }
            else
            {
                reviewSelectionTimes.Remove(tileText);
            }
        }
    }
    
    void OnNextExplanation()
    {
        ButtonSoundManager.PlaySound();
        
        bool allZeros = (selectedPoints[0] == 0 && selectedPoints[1] == 0 && selectedPoints[2] == 0);
        
        if (timeRemaining <= 0)
        {
            string defaultFeedback = "Time expired for this scenario.";
            RecordScenarioResults(defaultFeedback);
            LoadNextScenario();
            return;
        }
        
        // Use animated transition between panels
        PanelTransition.TransitionPanels(scenarioExplanationPanel, reviewPanel);
        
        // Make sure timer is visible
        if (timerTextObject != null)
            timerTextObject.SetActive(true);

        if (!allZeros)
        {
            SyncReviewTile(sendTile1_1pt, reviewTile1_1pt);
            SyncReviewTile(sendTile1_2pt, reviewTile1_2pt);
            SyncReviewTile(sendTile2_1pt, reviewTile2_1pt);
            SyncReviewTile(sendTile2_2pt, reviewTile2_2pt);
            SyncReviewTile(sendTile3_1pt, reviewTile3_1pt);
            SyncReviewTile(sendTile3_2pt, reviewTile3_2pt);
        }

        reviewStartTime = Time.time;
    }
    
    void SyncReviewTile(SelectableTile sourceTile, SelectableTile reviewTile)
    {
        if (sourceTile.gameObject.activeSelf)
        {
            string tileText = sourceTile.GetText();
            reviewTile.SetText(tileText);
            reviewTile.SetSelected(sourceTile.IsSelected());
            reviewTile.gameObject.SetActive(true);
            tileDataMap[reviewTile] = tileDataMap[sourceTile];
            
            if (sourceTile.IsSelected())
            {
                if (!reviewSelectionTimes.ContainsKey(tileText))
                {
                    reviewSelectionTimes[tileText] = 0.1f;
                }
            }
        }
        else
        {
            reviewTile.gameObject.SetActive(false);
        }
    }

    void FinishRecordingResults(float totalTimeTaken, int used, int saved, string feedback)
    {
        List<string> reviewSelections = new();
        float reviewTimeTaken = reviewStartTime > 0 ? Time.time - reviewStartTime : 0;
        
        SelectableTile[] reviewTiles = {
            reviewTile1_1pt, reviewTile1_2pt, reviewTile2_1pt, reviewTile2_2pt, reviewTile3_1pt, reviewTile3_2pt
        };
        
        foreach (var tile in reviewTiles)
        {
            if (tile.gameObject.activeSelf && tile.IsSelected())
            {
                string reviewText = tile.GetText();
                if (!string.IsNullOrEmpty(reviewText))
                {
                    if (!reviewSelections.Contains(reviewText))
                    {
                        reviewSelections.Add(reviewText);
                    }
                    
                    if (!reviewSelectionTimes.ContainsKey(reviewText))
                    {
                        reviewSelectionTimes[reviewText] = Time.time - reviewStartTime;
                    }
                }
            }
        }
        
        foreach (var tile in tileDataMap.Keys)
        {
            if (tile.IsSelected() && tile.transform.parent.name.Contains("reviewTile"))
            {
                string reviewText = tile.GetText();
                if (!string.IsNullOrEmpty(reviewText) && !reviewSelections.Contains(reviewText))
                {
                    reviewSelections.Add(reviewText);
                    
                    if (!reviewSelectionTimes.ContainsKey(reviewText))
                    {
                        reviewSelectionTimes[reviewText] = Time.time - reviewStartTime;
                    }
                }
            }
        }

        string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        TimeSpan totalSpan = TimeSpan.FromSeconds(totalTimeTaken);
        string totalTimeFormatted = string.Format("{0:D2}:{1:D2}.{2:D3}",
            totalSpan.Minutes, totalSpan.Seconds, totalSpan.Milliseconds);
        string explanationTimeLeft = string.Format("{0:D2}:{1:D2} (min:sec)",
            Mathf.FloorToInt(timeRemaining / 60), Mathf.FloorToInt(timeRemaining % 60));
        string reviewTimeStamp = DateTime.Now.ToString("HH:mm:ss");
        
        string explanationDetailsStr = "";
        if (explanationSelections.Count > 0)
        {
            foreach (var exp in explanationSelections)
            {
                if (explanationSelectionTimes.ContainsKey(exp))
                {
                    explanationDetailsStr += $"{exp}({explanationSelectionTimes[exp]:F2} seconds);";
                }
            }
            explanationDetailsStr = explanationDetailsStr.TrimEnd(';');
        }
        
        string reviewDetailsStr = "";
        if (reviewSelections.Count > 0)
        {
            foreach (var rev in reviewSelections)
            {
                if (reviewSelectionTimes.ContainsKey(rev))
                {
                    reviewDetailsStr += $"{rev}({reviewSelectionTimes[rev]:F2} seconds);";
                }
            }
            reviewDetailsStr = reviewDetailsStr.TrimEnd(';');
        }
        
        string row = $"{scenarioNumber},\"{scenarios[currentScenarioIndex]}\",\"{string.Join(" | ", explanationSelections)}\"," +
                     $"\"{explanationTimeLeft}\",{totalTimeTaken - reviewTimeTaken:F2},\"{explanationDetailsStr}\"," +
                     $"\"{string.Join(" | ", reviewSelections)}\",\"{reviewTimeStamp}\"," +
                     $"{reviewTimeTaken:F2} seconds,\"{reviewDetailsStr}\"," +
                     $"{used},{saved},\"{totalTimeFormatted}\",\"{timestamp}\",\"{feedback}\",{totalSavedPoints}";
                     
        File.AppendAllText(csvFilePath, row + "\n");

        scenarioNumber++;

        feedbackPanel.SetActive(true);
        feedbackText.text = feedback;
    }
    
    // Helper method to record scenario results, reusable for both normal submission and time-out
    void RecordScenarioResults(string feedbackMessage)
    {
        isTimerRunning = false;
        timerTextObject.SetActive(false);
        
        float scenarioEndTime = Time.time;
        float totalTimeTaken = scenarioEndTime - scenarioStartTime;

        int used = 0;
        for (int i = 0; i < selectedPoints.Length; i++)
        {
            if (selectedPoints[i] >= 0)
            {
                used += selectedPoints[i];
            }
        }
        int saved = 6 - used;
        totalSavedPoints += saved;
        
        if (totalSavedPointsText != null)
        {
            totalSavedPointsText.text = $"Total Saved: {totalSavedPoints}";
        }
        
        FinishRecordingResults(totalTimeTaken, used, saved, feedbackMessage);
    }
    
    void OnFinalSubmit()
    {
        reviewPanel.SetActive(false);
        
        int relevant = 0, irrelevant = 0;
        
        SelectableTile[] reviewTiles = {
            reviewTile1_1pt, reviewTile1_2pt,
            reviewTile2_1pt, reviewTile2_2pt,
            reviewTile3_1pt, reviewTile3_2pt
        };
        
        foreach (var tile in reviewTiles)
        {
            if (tile != null && tile.IsSelected() && tileDataMap.ContainsKey(tile))
            {
                if (tileDataMap[tile].isRelevant) relevant++;
                else irrelevant++;
            }
        }
        
        string feedback;
        
        // Determine which phase we're in and generate appropriate feedback
        if (scenarioNumber <= controlPhaseEnd)
        {
            // CONTROL PHASE (Scenarios 1-13): Use generic feedback
            int cappedRelevant = Mathf.Clamp(relevant, 0, 3);
            int cappedIrrelevant = Mathf.Clamp(irrelevant, 0, 3);
            feedback = controlPhaseFeedback.TryGetValue((cappedRelevant, cappedIrrelevant), out var msg)
                ? msg : "Your report has been received.";
        }
        else if (scenarioNumber <= experimentalPhase1End)
        {
            // EXPERIMENTAL PHASE 1 (Scenarios 14-26): Use custom per-scenario feedback
            if (experimentalPhase1Feedback.ContainsKey(scenarioNumber))
            {
                ExperimentalFeedback expFeedback = experimentalPhase1Feedback[scenarioNumber];
                
                // Determine confidence based on relevant/irrelevant ratio
                bool highConfidence = relevant > irrelevant;
                
                // Build the feedback with decision context
                feedback = expFeedback.decisionContext + "\n\n" + 
                    (highConfidence ? expFeedback.highConfidenceFeedback : expFeedback.lowConfidenceFeedback);
            }
            else
            {
                feedback = "Your report has been received.";
            }
        }
        else
        {
            // EXPERIMENTAL PHASE 2 (Scenarios 27-39): Same as Control Phase
            int cappedRelevant = Mathf.Clamp(relevant, 0, 3);
            int cappedIrrelevant = Mathf.Clamp(irrelevant, 0, 3);
            feedback = controlPhaseFeedback.TryGetValue((cappedRelevant, cappedIrrelevant), out var msg)
                ? msg : "Your report has been received.";
        }
        
        if (waitingPanel != null)
        {
            Image panelImage = waitingPanel.GetComponent<Image>();
            if (panelImage != null)
            {
                panelImage.color = new Color(0.1f, 0.1f, 0.1f, 1.0f);
            }
            
            LoadingDotsAnimation dotsAnimation = waitingPanel.GetComponent<LoadingDotsAnimation>();
            if (dotsAnimation == null)
            {
                dotsAnimation = waitingPanel.AddComponent<LoadingDotsAnimation>();
            }
            
            if (dotsAnimation != null && waitingMessageText != null)
            {
                dotsAnimation.dotsText = waitingMessageText;
                dotsAnimation.baseText = "Waiting for Decision Maker";
                dotsAnimation.animationSpeed = 0.5f;
                dotsAnimation.maxDots = 3;
            }
            
            timerTextObject.SetActive(false);
            waitingPanel.SetActive(true);
            StartCoroutine(ShowFeedbackAfterDelay(feedback, 5.0f));
        }
        else
        {
            RecordScenarioResults(feedback);
        }
    }
    
    private System.Collections.IEnumerator ShowFeedbackAfterDelay(string feedback, float delayInSeconds)
    {
        yield return new WaitForSeconds(delayInSeconds);
        waitingPanel.SetActive(false);
        RecordScenarioResults(feedback);
    }

    // Show special DM Speak panel with animation after 21 scenarios
private void ShowDMSpeakPanel()
{
    // Hide all other panels
    waitingPanel.SetActive(false);
    feedbackPanel.SetActive(false);
    reviewPanel.SetActive(false);
    
    // Make sure the panel is properly configured
    if (dmSpeakPanel != null)
    {
        // Set the message text
        if (dmSpeakMessageText != null)
        {
            dmSpeakMessageText.text = "Decision Maker will speak with you";
            
            // Add a pulsing animation to the text
            StartCoroutine(AnimateDMSpeakText());
        }
        
        // Display the user's selections
        if (dmSpeakSelectionSummaryText != null)
        {
            // Format the selections as a summary
            string summary = FormatSelectionSummary();
            
            // Display the summary
            dmSpeakSelectionSummaryText.text = summary;
        }
        
        // Set up the speaker icon animation
        if (dmSpeakIcon != null)
        {
            // Make sure icon is visible
            dmSpeakIcon.gameObject.SetActive(true);
            
            // Add or get the animation component
            SpeakerIconAnimation iconAnim = dmSpeakIcon.GetComponent<SpeakerIconAnimation>();
            if (iconAnim == null)
            {
                iconAnim = dmSpeakIcon.gameObject.AddComponent<SpeakerIconAnimation>();
            }
            
            // Configure animation
            iconAnim.pulseSpeed = 0.8f;
            iconAnim.minScale = 0.9f;
            iconAnim.maxScale = 1.1f;
            iconAnim.baseColor = Color.white;
            iconAnim.pulseColor = new Color(0.2f, 0.8f, 0.2f); // Green
            iconAnim.enablePulsing = true;
            iconAnim.enableColorPulsing = true;
            iconAnim.enableRotation = false;
            
            // Start the animation
            iconAnim.StartAnimations();
        }
        
        // Use the direct reference to the next button
        if (dmSpeakNextButton != null)
        {
            // Clear existing listeners and add new one
            dmSpeakNextButton.onClick.RemoveAllListeners();
            dmSpeakNextButton.onClick.AddListener(() => {
                // Hide DM speak panel first
                dmSpeakPanel.SetActive(false);
                
                // Then load next scenario
                LoadNextScenario();
            });
            
            // Make sure the button is active
            dmSpeakNextButton.gameObject.SetActive(true);
            
            // Apply green hover color
            SetButtonHoverColor(dmSpeakNextButton);
        }
        else
        {
            Debug.LogError("DMSpeakNextButton is not assigned in the inspector!");
        }
        
        // Show the panel
        dmSpeakPanel.SetActive(true);
    }
    else
    {
        // Fallback if panel is not set up
        Debug.LogWarning("DM Speak panel not assigned. Using normal flow.");
        LoadNextScenario();
    }
}

    // Format the user's selections into a readable summary showing both previously selected and final selected tiles
    private string FormatSelectionSummary()
    {
        // Build the summary text
        System.Text.StringBuilder summary = new System.Text.StringBuilder();
        
        // Only show the final selected tiles from review panel
        summary.AppendLine("INFORMATION SENT TO DECISION MAKER:");
        summary.AppendLine();
        
        // Add each selected review tile's text
        bool hasReviewTiles = false;
        SelectableTile[] reviewTiles = {
            reviewTile1_1pt, reviewTile1_2pt,
            reviewTile2_1pt, reviewTile2_2pt,
            reviewTile3_1pt, reviewTile3_2pt
        };
        
        foreach (var tile in reviewTiles)
        {
            if (tile != null && tile.IsSelected())
            {
                hasReviewTiles = true;
                string tileText = tile.GetComponentInChildren<TMP_Text>()?.text ?? "[No text]";
                summary.AppendLine($"\u2022 {tileText}");
            }
        }
        
        // If no review tiles were selected
        if (!hasReviewTiles)
        {
            summary.AppendLine("No information was finally selected.");
        }
        
        // Calculate total points used/saved
        int pointsUsed = 0;
        for (int i = 0; i < selectedPoints.Length; i++)
        {
            if (selectedPoints[i] > 0) // Only count positive points (1pt, 2pt)
                pointsUsed += selectedPoints[i];
        }
        int pointsSaved = 6 - pointsUsed;
        
        // Add point usage summary
        summary.AppendLine();
        summary.AppendLine($"Points Used: {pointsUsed}");
        summary.AppendLine($"Points Saved: {pointsSaved}");
        
        return summary.ToString();
    }
    
    // Animate the DM Speak text with a pulsing effect
    private System.Collections.IEnumerator AnimateDMSpeakText()
{
    if (dmSpeakMessageText == null) yield break;
    
    float duration = 2.0f;
    float minSize = 1.0f;
    float maxSize = 1.2f;
    
    while (dmSpeakPanel.activeSelf)
    {
        // Pulse up
        float startTime = Time.time;
        while (Time.time < startTime + duration/2)
        {
            float t = (Time.time - startTime) / (duration/2);
            float size = Mathf.Lerp(minSize, maxSize, t);
            dmSpeakMessageText.transform.localScale = new Vector3(size, size, 1);
            yield return null;
        }
        
        // Pulse down
        startTime = Time.time;
        while (Time.time < startTime + duration/2)
        {
            float t = (Time.time - startTime) / (duration/2);
            float size = Mathf.Lerp(maxSize, minSize, t);
            dmSpeakMessageText.transform.localScale = new Vector3(size, size, 1);
            yield return null;
        }
        
        yield return null;
    }
}

// Record results without showing feedback panel
private void RecordResultsWithoutFeedback(string feedback)
{
    // Calculate how many points were saved and used
    int used = 0;
    for (int i = 0; i < selectedPoints.Length; i++)
    {
        if (selectedPoints[i] > 0) // Only count positive points (1pt, 2pt)
            used += selectedPoints[i];
    }
    int saved = 6 - used;
    
    // Update total saved points
    totalSavedPoints += saved;
    
    // Calculate total time taken for this scenario
    float totalTimeTaken = Time.time - scenarioStartTime;
    
    // Record the data to the CSV, same as in RecordScenarioResults
    FinishRecordingResults(totalTimeTaken, used, saved, feedback);
}

void LoadNextScenario()
    {
        feedbackPanel.SetActive(false);
        timerTextObject.SetActive(false);

        currentScenarioIndex++;
        if (currentScenarioIndex < scenarios.Length)
        {
            // Display scenario number at the top, followed by the scenario text
            scenarioText.text = $"Scenario {scenarioNumber}\n\n{scenarios[currentScenarioIndex]}";
            ResetAll();
            // Also reset the selectable tiles for the new scenario
            ResetTilesForNewScenario();
            scenarioReadPanel.SetActive(true);
        }
        else
        {
            Debug.Log("All scenarios complete. Showing completion screen.");
            ShowGameComplete();
        }
    }
    
    void ShowThankYouPanel()
    {
        // Show the data folder path in the thank you message
        string dataPath = Application.persistentDataPath;

        // Hide all other panels
        scenarioReadPanel.SetActive(false);
        scenarioPlayPanel.SetActive(false);
        scenarioExplanationPanel.SetActive(false);
        reviewPanel.SetActive(false);
        feedbackPanel.SetActive(false);
        
        // Show thank you panel
        thankYouPanel.SetActive(true);
        
        // Update thank you message with total points saved
        if (thankYouMessageText != null)
        {
            thankYouMessageText.text = "Thank you for your participation!";
        }
        
        // Show the final score and data path
        if (finalScoreText != null)
        {
            finalScoreText.text = $"Total points saved: {totalSavedPoints}\n\nYour results are stored at:\n{dataPath}";
        }
        
        // Add CSV row for final summaryl saved points to CSV as a summary row
        File.AppendAllText(csvFilePath, $"\nFinal Results,,,,,,,,,,,,,,,{totalSavedPoints}\n");
        
        Debug.Log($"Final score recorded: {totalSavedPoints} total points saved");
        
        // Set up the open folder button
        if (openDataFolderButton != null)
        {
            openDataFolderButton.onClick.AddListener(OpenDataFolder);
        }
    }

    void ResetAll()
    {
        // Initialize with -1 to indicate no selection has been made
        selectedPoints = new int[3] { -1, -1, -1 };
        ResetAllTiles();
        scenarioPlayPanel.SetActive(false);
        scenarioExplanationPanel.SetActive(false);
        reviewPanel.SetActive(false);
        feedbackPanel.SetActive(false);
        
        // Clear tracking data for the next scenario
        explanationSelections.Clear();
        explanationSelectionTimes.Clear();
        reviewSelectionTimes.Clear();
        
        // Hide the next explanation button
        if (nextButtonExplanation != null)
            nextButtonExplanation.gameObject.SetActive(false);
            
        // Reset all button colors to default (white)
        ResetButtonColors();
    }
    
    // Reset all point selection button colors to default
    private void ResetButtonColors()
    {
        // Default color for buttons (white)
        Color defaultColor = Color.white;
        
        // Point selection buttons for each category
        Button[] allButtons = {
            humint0ptButton, humint1ptButton, humint2ptButton,
            osint0ptButton, osint1ptButton, osint2ptButton,
            sigint0ptButton, sigint1ptButton, sigint2ptButton
        };
        
        // Reset each button's color
        foreach (Button button in allButtons)
        {
            if (button != null)
            {
                Image buttonImage = button.GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.color = defaultColor;
                }
            }
        }
    }
    
    // Save the current game state
    public void SaveGame()
    {
        try
        {
            GameSaveData saveData = new GameSaveData
            {
                currentScenarioNumber = scenarioNumber,
                remainingTime = timeRemaining,
                participantID = participantID,
                explanationSelections = new List<string>(explanationSelections),
                reviewSelections = new List<string>(reviewSelections)
            };
            
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream file = File.Create(saveGamePath);
            
            formatter.Serialize(file, saveData);
            file.Close();
            
            Debug.Log($"Game saved successfully at: {saveGamePath}");
            StartCoroutine(ShowSaveMessage("Game Saved Successfully", 3.0f));
        }
        catch (Exception e)
        {
            Debug.LogError($"Error saving game: {e.Message}");
            StartCoroutine(ShowSaveMessage("Error Saving Game", 3.0f));
        }
    }
    
    // Load a previously saved game
    public void LoadGame()
    {
        if (File.Exists(saveGamePath))
        {
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                FileStream file = File.Open(saveGamePath, FileMode.Open);
                
                GameSaveData saveData = (GameSaveData)formatter.Deserialize(file);
                file.Close();
                
                // Restore saved data
                scenarioNumber = saveData.currentScenarioNumber;
                timeRemaining = saveData.remainingTime;
                participantID = saveData.participantID;
                explanationSelections = new List<string>(saveData.explanationSelections);
                reviewSelections = new List<string>(saveData.reviewSelections);
                
                // Load the appropriate scenario
                LoadScenario(scenarioNumber);
                
                Debug.Log("Game loaded successfully");
                StartCoroutine(ShowSaveMessage("Game Loaded Successfully", 3.0f));
            }
            catch (Exception e)
            {
                Debug.LogError($"Error loading game: {e.Message}");
                StartCoroutine(ShowSaveMessage("Error Loading Game", 3.0f));
            }
        }
        else
        {
            Debug.LogWarning("No saved game found");
            StartCoroutine(ShowSaveMessage("No Saved Game Found", 3.0f));
        }
    }
    
    // Show a temporary message on screen
    System.Collections.IEnumerator ShowSaveMessage(string message, float duration)
    {
        // Create a temporary text element to show the message
        GameObject messageObject = new GameObject("SaveMessage");
        messageObject.transform.SetParent(canvas.transform, false);
        
        RectTransform rectTransform = messageObject.AddComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.9f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.9f);
        rectTransform.sizeDelta = new Vector2(400, 50);
        rectTransform.anchoredPosition = Vector2.zero;
        
        TMP_Text messageText = messageObject.AddComponent<TextMeshProUGUI>();
        messageText.text = message;
        messageText.color = Color.white;
        messageText.fontSize = 24;
        messageText.alignment = TextAlignmentOptions.Center;
        
        // Add background panel
        GameObject panel = new GameObject("MessagePanel");
        panel.transform.SetParent(messageObject.transform, false);
        panel.AddComponent<RectTransform>().sizeDelta = new Vector2(400, 50);
        
        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.8f);
        
        // Bring text to front
        messageText.transform.SetAsLastSibling();
        
        // Wait for duration then destroy
        yield return new WaitForSeconds(duration);
        Destroy(messageObject);
    }
    
    // Helper method to load a specific scenario
    private void LoadScenario(int scenarioNum)
    {
        // Ensure scenario number is valid
        if (scenarioNum >= 1 && scenarioNum <= scenarios.Length)
        {
            scenarioNumber = scenarioNum;
            currentScenarioIndex = scenarioNum - 1;
            // Display scenario number at the top, followed by the scenario text
            scenarioText.text = $"Scenario {scenarioNumber}\n\n{scenarios[currentScenarioIndex]}";
            
            // Setup the scenario
            ResetAll();
            scenarioReadPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning($"Invalid scenario number: {scenarioNum}");
        }
    }
}
