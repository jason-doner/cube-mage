using UnityEngine;
using UnityEngine.UI;

public class CooldownUI : MonoBehaviour
{
    public Image cooldownImage;

    private Mage mageScript;

    // Update is called once per frame
    void Update()
    {
        if (mageScript)
        {
            float remaining = mageScript.GetCooldownRemaining();
            float duration = mageScript.GetCooldownDuration();
            cooldownImage.fillAmount = (duration - remaining) / duration;
        }
    }

    public void setMageScript(Mage mage)
    {
        mageScript = mage;
    }
}
