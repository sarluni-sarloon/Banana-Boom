using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] private Weapon[] allWeaponsInInspector;
    [SerializeField] private Transform weaponHolder;

    [SerializeField] private WeaponUI weaponUI;

    //instanciamos
    private CircularList<Weapon> weaponCircularList = new CircularList<Weapon>();

    //jugador dueno de este WeaponManager: aturdido no puede disparar ni cambiar de arma
    private PlayerControler owner;
    private bool IsBlocked => owner != null && owner.IsStunned;

    private void Start()
    {
        owner = GetComponentInParent<PlayerControler>();

        Weapon[] weaponsInHierarchy = weaponHolder.GetComponentsInChildren<Weapon>(true);

        if (weaponsInHierarchy.Length == 0)
        {
            Debug.LogError("No se encontraron armas en el WeaponHolder");
            return;
        }

        foreach (Weapon w in weaponsInHierarchy)
        {
            weaponCircularList.Add(w);
            w.gameObject.SetActive(false);
            w.transform.SetParent(weaponHolder, false);
            w.transform.localPosition = Vector3.zero;
            w.transform.localRotation = Quaternion.identity;
            if (w.TryGetComponent<WeaponEffects>(out var effects))
            {
                effects.SetOrigin(Vector3.zero);
            }
        }

        // Equipa la primera arma
        EquipCurrentWeapon(false);
    }

    public void OnNextWeapon(InputAction.CallbackContext context)
    {
        if (!context.performed || IsBlocked)
        {
            return;
        }

        //desactiva lo visual de larma actual
        weaponCircularList.GetCurrent()?.gameObject.SetActive(false);

        //avanza circulamente
        weaponCircularList.Next();

        //activa y equipar la nueva arma
        EquipCurrentWeapon(true);
    }

    public void OnPreviousWeapon(InputAction.CallbackContext context)
    {
        if (!context.performed || IsBlocked)
        { 
            return;
        }
        //desactiva lo visual del arma
        weaponCircularList.GetCurrent()?.gameObject.SetActive(false);
        //pa retroceder un nodo, lo mismo q el anterior
        weaponCircularList.Prev();
        EquipCurrentWeapon(true);
    }

    private void EquipCurrentWeapon(bool playSwitchEffect)
    {
        Weapon current = weaponCircularList.GetCurrent();
        if (current == null)
        {
            return;
        }

        current.Equip();
        current.gameObject.SetActive(true);

        if (playSwitchEffect && current.TryGetComponent<WeaponEffects>(out var effects))
        {
            effects.PlaySwitchTween();
        }

        if (weaponUI != null)
        {
            weaponUI.UpdateWeaponIcon(current.weaponIcon);
        }
    }

    public void OnFireWeapon(InputAction.CallbackContext context)
    {
        if (context.performed && !IsBlocked)
        {
            //llamo al metodo del arma actual, cuando presiono el boton de disparo
            weaponCircularList.GetCurrent()?.Fire();
        }
    }

    public void OnReloadWeapon(InputAction.CallbackContext context)
    {
        if (context.performed && !IsBlocked)
        {
            weaponCircularList.GetCurrent()?.Reload();
        }
    }
}
