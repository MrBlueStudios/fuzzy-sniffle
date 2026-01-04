
using UnityEngine;
using LuaMeister.ScriptableEvents.Runtime;

namespace LuaMeister.ScriptableEvents.Primitives
{
    [CreateAssetMenu(menuName = "LuaMeister/Scriptable Events/New Bool Event", fileName = "New Bool Event", order = 1)]
    public class ScriptableBoolEvent : ScriptableEvent<bool> { }
}