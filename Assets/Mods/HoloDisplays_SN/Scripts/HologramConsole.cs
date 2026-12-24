using System;
using Nautilus.Utility;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// The console screen. It reports button presses, and shows what it is given.
    /// </summary>
    public class HologramConsole : MonoBehaviour
    {
        private const string NoObjectsTextKey = "HoloDisplay_NoObjects";

        [BoxGroup("UI")] [Required] [SerializeField] private GameObject screen;
        [BoxGroup("UI")] [Tooltip("Lets the screen respond to the pointer")]
        [Required] [SerializeField] private CanvasGroup screenGroup;
        [BoxGroup("UI")] [SerializeField] private TextMeshProUGUI objectNameText;
        [BoxGroup("UI")] [SerializeField] private Button previousObjectButton;
        [BoxGroup("UI")] [SerializeField] private Button nextObjectButton;
        [BoxGroup("UI")] [SerializeField] private Button decreaseRotationSpeedButton;
        [BoxGroup("UI")] [SerializeField] private Button increaseRotationSpeedButton;
        [BoxGroup("UI")] [SerializeField] private Button decreaseScaleButton;
        [BoxGroup("UI")] [SerializeField] private Button increaseScaleButton;

        internal event Action PreviousObjectPressed;
        internal event Action NextObjectPressed;
        internal event Action DecreaseSpeedPressed;
        internal event Action IncreaseSpeedPressed;
        internal event Action DecreaseScalePressed;
        internal event Action IncreaseScalePressed;

        private void OnEnable()
        {
            previousObjectButton.onClick.AddListener(PreviousObject);
            nextObjectButton.onClick.AddListener(NextObject);
            decreaseRotationSpeedButton.onClick.AddListener(DecreaseRotationSpeed);
            increaseRotationSpeedButton.onClick.AddListener(IncreaseRotationSpeed);
            decreaseScaleButton.onClick.AddListener(DecreaseScale);
            increaseScaleButton.onClick.AddListener(IncreaseScale);
        }

        private void OnDisable()
        {
            previousObjectButton.onClick.RemoveListener(PreviousObject);
            nextObjectButton.onClick.RemoveListener(NextObject);
            decreaseRotationSpeedButton.onClick.RemoveListener(DecreaseRotationSpeed);
            increaseRotationSpeedButton.onClick.RemoveListener(IncreaseRotationSpeed);
            decreaseScaleButton.onClick.RemoveListener(DecreaseScale);
            increaseScaleButton.onClick.RemoveListener(IncreaseScale);
        }

        /// <summary>
        /// Turns the screen on or off. Turning it off also releases the player's cursor.
        /// </summary>
        internal void SetScreenActive(bool isActive)
        {
            screen.SetActive(isActive);
        }

        /// <summary>
        /// Shows or hides the buttons. While they are hidden, the screen still shows the object's name but can't be used.
        /// </summary>
        internal void SetButtonsActive(bool isActive)
        {
            screenGroup.blocksRaycasts = isActive;
            previousObjectButton.gameObject.SetActive(isActive);
            nextObjectButton.gameObject.SetActive(isActive);
            decreaseRotationSpeedButton.gameObject.SetActive(isActive);
            increaseRotationSpeedButton.gameObject.SetActive(isActive);
            decreaseScaleButton.gameObject.SetActive(isActive);
            increaseScaleButton.gameObject.SetActive(isActive);
        }

        /// <summary>
        /// Replaces the exported font and image material, which don't display correctly in the game, with the game's own
        /// </summary>
        internal void ApplyGameStyle()
        {
            FontUtils.SetFontInChildren(screen, FontUtils.Aller_Rg);
            foreach (Image image in screen.GetComponentsInChildren<Image>(true))
            {
                image.material = MaterialUtils.HolographicUIMaterial;
            }
        }

        /// <summary>
        /// Shows the name of the selected object, or a message if it is null because none are available
        /// </summary>
        internal void ShowObject(HologramEntry entry)
        {
            bool isAvailable = !(entry is null);
            objectNameText.text = isAvailable ? entry.Name : Language.main.Get(NoObjectsTextKey);
            previousObjectButton.interactable = isAvailable;
            nextObjectButton.interactable = isAvailable;
        }

        /// <summary>
        /// Disables a speed button when the speed is at its limit
        /// </summary>
        internal void SetSpeedButtons(bool canDecrease, bool canIncrease)
        {
            decreaseRotationSpeedButton.interactable = canDecrease;
            increaseRotationSpeedButton.interactable = canIncrease;
        }

        /// <summary>
        /// Disables a scale button when the scale is at its limit
        /// </summary>
        internal void SetScaleButtons(bool canDecrease, bool canIncrease)
        {
            decreaseScaleButton.interactable = canDecrease;
            increaseScaleButton.interactable = canIncrease;
        }

        private void IncreaseRotationSpeed()
        {
            IncreaseSpeedPressed?.Invoke();
        }

        private void DecreaseRotationSpeed()
        {
            DecreaseSpeedPressed?.Invoke();
        }

        private void IncreaseScale()
        {
            IncreaseScalePressed?.Invoke();
        }

        private void DecreaseScale()
        {
            DecreaseScalePressed?.Invoke();
        }

        private void NextObject()
        {
            NextObjectPressed?.Invoke();
        }

        private void PreviousObject()
        {
            PreviousObjectPressed?.Invoke();
        }

#if UNITY_EDITOR
        [Button("Prev Model")]
        private void PrevModel()
        {
            PreviousObject();
        }
        
        [Button("Next Model")]
        private void NextModel()
        {
            NextObject();
        }
        
        [Button("Inc Rotation")]
        private void IncRotation()
        {
            IncreaseRotationSpeed();
        }
        
        [Button("Dec Rotation")]
        private void DecRotation()
        {
            DecreaseRotationSpeed();
        }
#endif
    }
}