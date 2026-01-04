
using UnityEngine;
using LuaMeister.ScriptableEvents.Runtime;

namespace LuaMeister.ScriptableEvents
{
    [CreateAssetMenu(menuName = "LuaMeister/Scriptable Events/New Float Event", fileName = "New Float Event", order = 2)]
    public class ScriptableFloatEvent : ScriptableEvent<float> { }
}