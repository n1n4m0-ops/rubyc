using UnityEngine;

namespace Starfall.Player
{
    public sealed class WeaponLoadout : MonoBehaviour
    {
        [System.Serializable]
        public struct Weapon
        {
            public string name;
            public float damage;
            public float fireRate;
            public int magazineSize;
            public int reserveAmmo;
            public int ammoInMagazine;
        }

        [SerializeField] private Weapon primary = new Weapon { name = "Pulse Rifle", damage = 34f, fireRate = 4f, magazineSize = 24, reserveAmmo = 96, ammoInMagazine = 24 };
        [SerializeField] private Weapon secondary = new Weapon { name = "Scatter Carbine", damage = 58f, fireRate = 1.2f, magazineSize = 6, reserveAmmo = 36, ammoInMagazine = 6 };
        private int selectedIndex;

        public Weapon Primary => primary;
        public Weapon Secondary => secondary;
        public Weapon ActiveWeapon => selectedIndex == 0 ? primary : secondary;
        public int SelectedIndex => selectedIndex;

        public void ToggleWeapon()
        {
            selectedIndex = 1 - selectedIndex;
        }

        public bool TryConsumeAmmo()
        {
            if (selectedIndex == 0)
            {
                if (primary.ammoInMagazine <= 0) return false;
                primary.ammoInMagazine--;
            }
            else
            {
                if (secondary.ammoInMagazine <= 0) return false;
                secondary.ammoInMagazine--;
            }
            return true;
        }

        public bool Reload()
        {
            if (selectedIndex == 0)
            {
                int needed = primary.magazineSize - primary.ammoInMagazine;
                int loaded = Mathf.Min(needed, primary.reserveAmmo);
                primary.reserveAmmo -= loaded;
                primary.ammoInMagazine += loaded;
                return loaded > 0;
            }
            int secondaryNeeded = secondary.magazineSize - secondary.ammoInMagazine;
            int secondaryLoaded = Mathf.Min(secondaryNeeded, secondary.reserveAmmo);
            secondary.reserveAmmo -= secondaryLoaded;
            secondary.ammoInMagazine += secondaryLoaded;
            return secondaryLoaded > 0;
        }

        public void AddReserveAmmo(int primaryAmmo, int secondaryAmmo)
        {
            primary.reserveAmmo += Mathf.Max(0, primaryAmmo);
            secondary.reserveAmmo += Mathf.Max(0, secondaryAmmo);
        }
    }
}
