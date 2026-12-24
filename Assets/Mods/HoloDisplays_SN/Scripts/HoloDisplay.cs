using Sirenix.OdinInspector;
using UnityEngine;
using static DaftAppleGames.HoloDisplays.HoloDisplaysPlugin;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// Owns the selected object and rotation speed of one Holo Display, and connects its console to its projector
    /// </summary>
    public class HoloDisplay : MonoBehaviour, IConstructable
    {
        [BoxGroup("Components")] [Required] [SerializeField] private HologramConsole console;
        [BoxGroup("Components")] [Required] [SerializeField] private HologramProjector projector;
        [BoxGroup("Components")] [Required] [SerializeField] private PowerConsumer powerConsumer;

        [BoxGroup("Rotation Settings")] [SerializeField] private float defaultRotationSpeed = 10f;
        [BoxGroup("Rotation Settings")] [SerializeField] private float maxRotationSpeed = 50f;
        [BoxGroup("Rotation Settings")] [SerializeField] private float minRotationSpeed = -50f;
        [BoxGroup("Rotation Settings")] [SerializeField] private float rotationSpeedStep = 10f;

        private string selectedKey;
        private HologramEntry selectedEntry;
        private float rotationSpeed;
        private int catalogVersion;
        private bool isInitialised;
        private bool isOn;

        private void Awake()
        {
            console.SetScreenActive(false);
        }

        private void OnEnable()
        {
            console.PreviousObjectPressed += SelectPrevious;
            console.NextObjectPressed += SelectNext;
            console.DecreaseSpeedPressed += DecreaseRotationSpeed;
            console.IncreaseSpeedPressed += IncreaseRotationSpeed;
        }

        // The game disables this component while the display is not fully built
        private void OnDisable()
        {
            console.PreviousObjectPressed -= SelectPrevious;
            console.NextObjectPressed -= SelectNext;
            console.DecreaseSpeedPressed -= DecreaseRotationSpeed;
            console.IncreaseSpeedPressed -= IncreaseRotationSpeed;
            SetOn(false);
        }

        private void Update()
        {
            if (!isInitialised)
            {
                // The encyclopaedia may not be complete until loading ends
                if (WaitScreen.IsWaiting)
                {
                    return;
                }
                Initialise();
            }

            if (catalogVersion != HologramCatalog.Main.Version)
            {
                RefreshSelection();
            }

            bool isPowered = powerConsumer.IsPowered();
            if (isPowered != isOn)
            {
                SetOn(isPowered);
            }
        }

        /// <summary>
        /// Forgets the saved state when deconstruction starts, and saves it again if construction completes
        /// </summary>
        public void OnConstructedChanged(bool constructed)
        {
            if (!constructed)
            {
                SaveData.Displays.Remove(GetId());
            }
            else if (isInitialised)
            {
                Save();
            }
        }

        /// <summary>
        /// Allows deconstruction at any time
        /// </summary>
        public bool CanDeconstruct(out string reason)
        {
            reason = null;
            return true;
        }

        /// <summary>
        /// Stops the base piece that the display stands on from being deconstructed first
        /// </summary>
        public bool IsDeconstructionObstacle()
        {
            return true;
        }

        private void Initialise()
        {
            isInitialised = true;
            rotationSpeed = defaultRotationSpeed;
            if (SaveData.Displays.TryGetValue(GetId(), out HoloDisplayState state))
            {
                selectedKey = state.ObjectKey;
                rotationSpeed = Mathf.Clamp(state.RotationSpeed, minRotationSpeed, maxRotationSpeed);
            }

            console.ApplyGameStyle();
            ApplyRotationSpeed();
            RefreshSelection();
        }

        /// <summary>
        /// Finds the selected object in the catalogue, or the first available one if it isn't there
        /// </summary>
        private void RefreshSelection()
        {
            catalogVersion = HologramCatalog.Main.Version;
            if (HologramCatalog.Main.TryGetEntry(selectedKey, out HologramEntry entry))
            {
                bool isSameObject = !(selectedEntry is null) && selectedEntry.Key == entry.Key;
                SetEntry(entry, !isSameObject);
                return;
            }

            // An object that is no longer available stays in the save, in case the mod that added it returns
            bool isFirstSelection = string.IsNullOrEmpty(selectedKey);
            SetEntry(HologramCatalog.Main.GetFirst(), true);
            if (isFirstSelection && !(selectedEntry is null))
            {
                Save();
            }
        }

        private void SelectPrevious()
        {
            SelectAdjacent(-1);
        }

        private void SelectNext()
        {
            SelectAdjacent(1);
        }

        private void SelectAdjacent(int direction)
        {
            HologramEntry entry = HologramCatalog.Main.GetAdjacent(selectedKey, direction);
            if (entry is null || entry.Key == selectedKey)
            {
                return;
            }

            SetEntry(entry, true);
            Save();
        }

        private void SetEntry(HologramEntry entry, bool isNewObject)
        {
            selectedEntry = entry;
            if (!(entry is null))
            {
                selectedKey = entry.Key;
            }

            console.ShowObject(entry);
            if (isOn && isNewObject)
            {
                ShowHologram();
            }
        }

        private void IncreaseRotationSpeed()
        {
            ChangeRotationSpeed(rotationSpeedStep);
        }

        private void DecreaseRotationSpeed()
        {
            ChangeRotationSpeed(-rotationSpeedStep);
        }

        private void ChangeRotationSpeed(float change)
        {
            rotationSpeed = Mathf.Clamp(rotationSpeed + change, minRotationSpeed, maxRotationSpeed);
            ApplyRotationSpeed();
            Save();
        }

        private void ApplyRotationSpeed()
        {
            projector.RotationSpeed = rotationSpeed;
            console.SetSpeedButtons(rotationSpeed > minRotationSpeed, rotationSpeed < maxRotationSpeed);
        }

        private void SetOn(bool on)
        {
            isOn = on;
            console.SetScreenActive(on);
            if (on)
            {
                ShowHologram();
            }
            else
            {
                projector.Hide();
            }
        }

        private void ShowHologram()
        {
            if (selectedEntry is null)
            {
                projector.Hide();
            }
            else
            {
                projector.Show(selectedEntry);
            }
        }

        private void Save()
        {
            SaveData.Displays[GetId()] = new HoloDisplayState { ObjectKey = selectedKey, RotationSpeed = rotationSpeed };
        }

        private string GetId()
        {
            return GetComponent<PrefabIdentifier>().Id;
        }
    }
}
