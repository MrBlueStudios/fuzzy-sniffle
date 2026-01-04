
using UnityEngine;
using LuaMeister.ScriptableEvents.Runtime;

namespace LuaMeister.ScriptableEvents
{
    [CreateAssetMenu(menuName = "LuaMeister/Scriptable Events/New Int Event", fileName = "New Int Event", order = 3)]
    public class ScriptableIntEvent : ScriptableEvent<int> { }
}