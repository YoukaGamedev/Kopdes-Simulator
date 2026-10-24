using UnityEngine;

namespace Kopdes
{
    public abstract class Interactable : MonoBehaviour
    {
        public abstract string Prompt(PlayerController p);
        public abstract void Interact(PlayerController p);
    }
}
