using UnityEngine;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// Makes the Crabsnake hologram swim. Its default pose is upright inside its mushroom, far from where its model is centred.
    /// </summary>
    internal class CrabsnakeHologramAnimation : MonoBehaviour
    {
        private static readonly int SwimState = Animator.StringToHash("chasing");
        private static readonly int SwimParameter = Animator.StringToHash("chase_mode");

        private void OnEnable()
        {
            // Done each time because an Animator forgets its state while inactive.
            // Without the parameter, the Animator would go back to the mushroom.
            Animator animator = GetComponent<Animator>();
            animator.SetBool(SwimParameter, true);
            animator.Play(SwimState, 0);
        }
    }
}
