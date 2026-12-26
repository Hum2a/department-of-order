using UnityEngine;

namespace Veyr
{
    public interface IInteractable { string Prompt { get; } }
    public sealed class Target : MonoBehaviour, IInteractable
    {
        public string id, label;
        [TextArea] public string note;
        public string Prompt => label;
    }
}
