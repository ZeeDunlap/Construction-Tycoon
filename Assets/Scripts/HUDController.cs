
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Objective")]
    public TMP_Text objectiveText;

    [Header("Currency")]
    public TMP_Text currencyText;
    public int money = 12450;

    [Header("Level and XP")]
    public TMP_Text levelText;
    public TMP_Text xpText;
    public Image xpBarFill;

    public int level = 1;
    public int currentXP = 35;
    public int xpToNextLevel = 100;

    void Start()
    {
        UpdateObjective();
        UpdateCurrency();
        UpdateXP();
    }

    public void UpdateObjective()
    {
        /*objectiveText.text =
            "CURRENT OBJECTIVE\n\n" +
            "Build a Foundation\n\n" +
            "Construct the foundation for the new warehouse.\n\n" +
            "Progress: 0/1";*/
    }

    public void UpdateCurrency()
    {
        currencyText.text = "CURRENCY\n$" + money.ToString("N0");
    }

    public void UpdateXP()
    {
        levelText.text = "Level " + level;
        xpText.text = currentXP + " / " + xpToNextLevel + " XP";

        if (xpBarFill != null && xpToNextLevel > 0)
        {
            xpBarFill.fillAmount =
                (float)currentXP / xpToNextLevel;
        }
        xpBarFill.rectTransform.localScale = new Vector3((float)currentXP / xpToNextLevel, 1, 1);
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateCurrency();
    }

    public void AddXP(int amount)
    {
        currentXP += amount;

        while (currentXP >= xpToNextLevel && xpToNextLevel > 0)
        {
            currentXP -= xpToNextLevel;
            level++;
            xpToNextLevel += 50;
        }

        UpdateXP();
    }
}
