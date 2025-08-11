using UnityEngine;
using UnityEngine.UI;

public class ClockUI : MonoBehaviour
{
    [SerializeField] private Image clockImage;


    private void Update()
    {
        clockImage.fillAmount = Level1Manager.Instance.GetTimeNormalized();
    }
}
