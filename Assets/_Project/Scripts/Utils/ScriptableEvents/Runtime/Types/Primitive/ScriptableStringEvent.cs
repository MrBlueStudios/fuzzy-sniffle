
using UnityEngine;
using LuaMeister.ScriptableEvents.Runtime;

namespace LuaMeister.ScriptableEvents
{
    [CreateAssetMenu(menuName = "LuaMeister/Scriptable Events/New String Event", fileName = "New String Event", order = 4)]
    public class ScriptableStringEvent : ScriptableEvent<string> { }
}