using UnityEngine;
using UnityEngine.UI;

public class Bar : MonoBehaviour
{
    [SerializeField] Image bar;

    public void UpdateBar(float fillAmount)
    {
        bar.fillAmount = fillAmount;
    }
}
