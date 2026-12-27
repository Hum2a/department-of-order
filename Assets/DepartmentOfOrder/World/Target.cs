using UnityEngine;

namespace Veyr
{
    public interface IInteractable { string Prompt { get; } }
    public sealed class Target : MonoBehaviour, IInteractable
    {
        public string id, label;
        [TextArea] public string note;
        // Phrase ids. The scene fills in the words when it opens.
        public string labelId, noteId;
        public string Prompt => label;
    }
}
