using UnityEngine;

namespace AceLand.Singleton
{
    public abstract class MonoSingleton : MonoBehaviour
    {
        public virtual void SceneInit()
        {
            // noop
        }
    }
    
    public abstract class MonoSingleton<T> : MonoSingleton
        where T : MonoSingleton<T>
    {
        public static T Instance { get; private set; }

        protected virtual void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = GetComponent<T>();
            transform.SetParent(null);
            DontDestroyOnLoad(this);
        }

        protected virtual void OnDestroy()
        {
            Instance = null;
        }
    }
}
