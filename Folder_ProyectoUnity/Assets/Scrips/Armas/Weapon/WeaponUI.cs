using UnityEngine;
using UnityEngine.UI;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] private Image weaponImage;

    public void UpdateWeaponIcon(Sprite newIcon)
    {
        if (weaponImage == null)
        {
            return;
        }

        weaponImage.sprite = newIcon;
        weaponImage.enabled = newIcon != null;
    }
}
