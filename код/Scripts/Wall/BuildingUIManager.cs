using UnityEngine;
using UnityEngine.UI;

public class BuildingUIManager : MonoBehaviour
{
    [Header("References")]
    public BuildingManager buildingManager;
    
    [Header("Building Buttons")]
    public Button wallButton;
    public Button towerButton;
    public Button gateButton;
    public Button donzonButton;
    public Button houseButton;
    
    [Header("Button Colors")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.green;
    
    private Button[] allButtons;
    private int currentSelectedIndex = -1;
    
    void Start()
    {
        if (buildingManager == null)
            buildingManager = FindAnyObjectByType<BuildingManager>();
        
        allButtons = new Button[] { wallButton, towerButton, gateButton, donzonButton,  houseButton};
        
        // Назначаем обработчики кнопок
        if (wallButton != null)
            wallButton.onClick.AddListener(() => SelectBuilding(0));
        
        if (towerButton != null)
            towerButton.onClick.AddListener(() => SelectBuilding(1));
        
        if (gateButton != null)
            gateButton.onClick.AddListener(() => SelectBuilding(2));

        if (donzonButton != null)
            donzonButton.onClick.AddListener(() => SelectBuilding(3));

        if (houseButton != null)
            houseButton.onClick.AddListener(() => SelectBuilding(4));    
    }
    
    void Update()
    {
        // Обновляем визуальное состояние каждые кадр
        if (buildingManager != null && currentSelectedIndex != buildingManager.currentObjectIndex)
        {
            currentSelectedIndex = buildingManager.currentObjectIndex;
            UpdateButtonsVisual();
        }
    }
    
    void SelectBuilding(int index)
    {
        if (buildingManager != null)
        {
            buildingManager.SelectObject(index);
            currentSelectedIndex = index;
            UpdateButtonsVisual();
        }
    }
    
    void UpdateButtonsVisual()
    {
        for (int i = 0; i < allButtons.Length; i++)
        {
            if (allButtons[i] != null)
            {
                ColorBlock colors = allButtons[i].colors;
                
                if (i == currentSelectedIndex)
                {
                    colors.normalColor = selectedColor;
                    colors.selectedColor = selectedColor;
                }
                else
                {
                    colors.normalColor = normalColor;
                    colors.selectedColor = normalColor;
                }
                
                allButtons[i].colors = colors;
            }
        }
    }
}