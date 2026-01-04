
namespace LuaMeister.ScriptableEvents.Runtime
{
    public interface IScriptableEventListener<T>
    {
        public void OnInvoke(T value);
    }
}